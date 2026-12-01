using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// One ingredient card: which image, what it's called, which 3D model appears on it
[Serializable]
public class IngredientCard
{
    public string imageName;    // must match the name in the Reference Image Library
    public string displayName;  // shown in the UI, e.g. "Kopi"
    public GameObject prefab;   // model spawned on the card
}

// One order: which cards must be brought together, and what appears after combining
[Serializable]
public class Recipe
{
    public string orderName;                      // e.g. "Kaya Toast Set A"
    public List<string> cards = new List<string>(); // image names needed (2 or 3)
    public GameObject resultPrefab;               // optional: model shown after combining
}

// Spawns models on the ingredient cards and detects when the right cards are brought together.
// GameManager tells it which recipe is the current order (SetRecipe) and listens to its events.
public class OrderMerger : MonoBehaviour
{
    [SerializeField] ARTrackedImageManager imageManager;

    [SerializeField] List<IngredientCard> ingredients = new List<IngredientCard>
    {
        new IngredientCard { imageName = "ToastSqu", displayName = "Kaya Toast" },
        new IngredientCard { imageName = "ToastTri", displayName = "French Toast" },
        new IngredientCard { imageName = "coffee",   displayName = "Kopi" },
        new IngredientCard { imageName = "tea",      displayName = "Teh" },
        new IngredientCard { imageName = "egg",      displayName = "Soft-boiled Eggs" },
    };

    [SerializeField] GameObject effectPrefab;      // particle burst when combining
    [SerializeField] float mergeDistance = 0.18f;  // metres: max distance between card centres

    // Events for GameManager
    public event Action<string> CardAppeared;  // display name of a newly scanned card
    public event Action<Recipe> Merged;        // the current order was combined
    public event Action WrongCombo;            // cards that are not in this order were put together

    readonly Dictionary<string, ARTrackedImage> images = new Dictionary<string, ARTrackedImage>();
    readonly Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();
    readonly HashSet<Transform> bouncing = new HashSet<Transform>();

    Recipe current;
    GameObject resultObj;
    bool merged;
    bool waitForSeparate;   // after serving, cards must be moved apart before the next combine
    float wrongCooldown;
    bool playing;

    // Models only show while the game is being played
    public bool Playing
    {
        get => playing;
        set { playing = value; RefreshAll(); }
    }

    void OnEnable()  => imageManager.trackablesChanged.AddListener(OnChanged);
    void OnDisable() => imageManager.trackablesChanged.RemoveListener(OnChanged);

    // ---------------- called by GameManager ----------------

    public void SetRecipe(Recipe recipe)
    {
        current = recipe;
        merged = false;
        DestroyResult();
        RefreshAll();
    }

    // After the order is served: remove the combined model, show the ingredients again
    public void ClearResult()
    {
        merged = false;
        waitForSeparate = true;
        DestroyResult();
        RefreshAll();
    }

    public string DisplayName(string imageName)
    {
        var card = ingredients.Find(i => i.imageName == imageName);
        return card != null && !string.IsNullOrEmpty(card.displayName) ? card.displayName : imageName;
    }

    // Debug / cheat: combine the current order without cards (for testing in the Editor)
    public void ForceMerge()
    {
        if (current == null || merged) return;
        Transform cam = Camera.main.transform;
        Vector3 pos = cam.position + cam.forward * 0.5f - cam.up * 0.1f;
        DoMerge(pos, null);
    }

    // ---------------- AR image events ----------------

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var img in args.added)
        {
            string n = img.referenceImage.name;
            if (string.IsNullOrEmpty(n)) continue;              // not one of our cards
            var card = ingredients.Find(i => i.imageName == n);
            if (card == null || card.prefab == null) continue;

            images[n] = img;
            var model = Instantiate(card.prefab, img.transform); // child of the card: follows it
            model.transform.localPosition = Vector3.zero;

            // "Aware when other AR objects appear": everything already on the table reacts
            foreach (var other in models.Values)
                if (other.activeSelf) StartCoroutine(Bounce(other.transform));

            models[n] = model;
            model.SetActive(IsVisible(n));
            if (playing) CardAppeared?.Invoke(card.displayName);
        }

        foreach (var img in args.updated)
        {
            string n = img.referenceImage.name;
            if (string.IsNullOrEmpty(n)) continue;
            if (models.TryGetValue(n, out var m)) m.SetActive(IsVisible(n));
        }
    }

    // ---------------- combine check (every frame) ----------------

    void Update()
    {
        if (!playing || current == null || merged) return;
        wrongCooldown -= Time.deltaTime;

        var tracked = new List<string>();
        foreach (var n in images.Keys) if (IsTracking(n)) tracked.Add(n);

        // After serving, wait until the player separates the cards
        if (waitForSeparate)
        {
            if (!AnyPairClose(tracked, out _, out _)) waitForSeparate = false;
            return;
        }

        // Correct: all cards of this order are visible and close together
        if (current.cards.TrueForAll(IsTracking) && MaxDistance(current.cards) <= mergeDistance)
        {
            var parent = images[current.cards[0]].transform;
            DoMerge(Centre(current.cards), parent);
            return;
        }

        // Wrong: two cards are close but at least one isn't in this order
        if (wrongCooldown <= 0f && AnyPairClose(tracked, out string a, out string b))
        {
            if (!current.cards.Contains(a) || !current.cards.Contains(b))
            {
                wrongCooldown = 2f;
                WrongCombo?.Invoke();
            }
        }
    }

    void DoMerge(Vector3 position, Transform parent)
    {
        merged = true;
        if (effectPrefab) Instantiate(effectPrefab, position, Quaternion.identity);

        if (current.resultPrefab)
        {
            resultObj = parent ? Instantiate(current.resultPrefab, parent) : Instantiate(current.resultPrefab);
            resultObj.transform.position = position;
            StartCoroutine(Bounce(resultObj.transform));
        }

        RefreshAll();
        Merged?.Invoke(current);
    }

    // ---------------- helpers ----------------

    bool IsTracking(string n) =>
        images.TryGetValue(n, out var img) && img != null && img.trackingState == TrackingState.Tracking;

    // A card's model is hidden while its combined result is showing
    bool IsVisible(string n)
    {
        bool usedInResult = merged && current != null && current.resultPrefab != null && current.cards.Contains(n);
        return playing && IsTracking(n) && !usedInResult;
    }

    void RefreshAll()
    {
        foreach (var kv in models)
            if (kv.Value) kv.Value.SetActive(IsVisible(kv.Key));
    }

    void DestroyResult()
    {
        if (resultObj) Destroy(resultObj);
        resultObj = null;
    }

    Vector3 Pos(string n) => images[n].transform.position;

    Vector3 Centre(List<string> cards)
    {
        Vector3 sum = Vector3.zero;
        foreach (var c in cards) sum += Pos(c);
        return sum / cards.Count;
    }

    float MaxDistance(List<string> cards)
    {
        float max = 0f;
        for (int i = 0; i < cards.Count; i++)
            for (int j = i + 1; j < cards.Count; j++)
                max = Mathf.Max(max, Vector3.Distance(Pos(cards[i]), Pos(cards[j])));
        return max;
    }

    bool AnyPairClose(List<string> cards, out string a, out string b)
    {
        for (int i = 0; i < cards.Count; i++)
            for (int j = i + 1; j < cards.Count; j++)
                if (Vector3.Distance(Pos(cards[i]), Pos(cards[j])) <= mergeDistance)
                {
                    a = cards[i]; b = cards[j];
                    return true;
                }
        a = b = null;
        return false;
    }

    IEnumerator Bounce(Transform t)
    {
        if (t == null || !bouncing.Add(t)) yield break;
        Vector3 baseScale = t.localScale;
        for (float x = 0f; x < 1f; x += Time.deltaTime * 3f)
        {
            if (t == null) yield break;
            t.localScale = baseScale * (1f + 0.3f * Mathf.Sin(x * Mathf.PI));
            yield return null;
        }
        if (t != null) t.localScale = baseScale;
        bouncing.Remove(t);
    }
}
