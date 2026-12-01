using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Controls the whole game flow:
// Login -> Start screen -> 5 orders (combine cards, tap Serve) -> End screen + coupon -> back to Start
public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] MyDatabase db;
    [SerializeField] AuthManager auth;
    [SerializeField] OrderMerger merger;

    [Header("Panels (only one shows at a time)")]
    [SerializeField] GameObject loginPanel;
    [SerializeField] GameObject startPanel;
    [SerializeField] GameObject hudPanel;
    [SerializeField] GameObject endPanel;

    [Header("Start screen")]
    [SerializeField] TMP_Text welcomeText;

    [Header("In-game HUD")]
    [SerializeField] TMP_Text orderText;
    [SerializeField] TMP_Text progressText;
    [SerializeField] TMP_Text hintText;
    [SerializeField] TMP_Text feedbackText;
    [SerializeField] GameObject serveButton;

    [Header("End screen")]
    [SerializeField] TMP_Text endText;
    [SerializeField] TMP_Text couponText;

    [Header("Error message (always on top)")]
    [SerializeField] TMP_Text errorText;

    [Header("Sounds (optional)")]
    [SerializeField] AudioSource sfx;
    [SerializeField] AudioClip appearClip;
    [SerializeField] AudioClip mergeClip;
    [SerializeField] AudioClip serveClip;
    [SerializeField] AudioClip wrongClip;
    [SerializeField] AudioClip winClip;

    [Header("Orders - keep 5 (same as MyDatabase.TotalOrders)")]
    [SerializeField] List<Recipe> orders = new List<Recipe>
    {
        new Recipe { orderName = "Kaya Toast Set A", cards = new List<string> { "ToastSqu", "egg", "coffee" } },
        new Recipe { orderName = "Kaya Toast Set E", cards = new List<string> { "ToastTri", "egg", "tea" } },
        new Recipe { orderName = "Kaya Toast & Kopi", cards = new List<string> { "ToastSqu", "coffee" } },
        new Recipe { orderName = "French Toast & Teh", cards = new List<string> { "ToastTri", "tea" } },
        new Recipe { orderName = "Eggs & Kopi", cards = new List<string> { "egg", "coffee" } },
    };

    [Header("Testing")]
    [SerializeField] bool debugKeys = true;   // M = combine current order instantly (Editor testing)

    int completed;
    Coroutine feedbackRoutine;
    Coroutine errorRoutine;

    // ---------------- setup ----------------

    void Start()
    {
        db.onPlayerLoaded.AddListener(ShowStart);
        db.onCouponGiven.AddListener(OnCouponGiven);
        db.onCouponAlreadyClaimed.AddListener(OnCouponAlreadyClaimed);
        db.onError.AddListener(ShowError);

        merger.CardAppeared += OnCardAppeared;
        merger.Merged += OnMerged;
        merger.WrongCombo += OnWrongCombo;

        if (feedbackText) feedbackText.gameObject.SetActive(false);
        if (errorText) errorText.gameObject.SetActive(false);
        merger.Playing = false;
        ShowOnly(loginPanel);
    }

    void OnDestroy()
    {
        if (db != null)
        {
            db.onPlayerLoaded.RemoveListener(ShowStart);
            db.onCouponGiven.RemoveListener(OnCouponGiven);
            db.onCouponAlreadyClaimed.RemoveListener(OnCouponAlreadyClaimed);
            db.onError.RemoveListener(ShowError);
        }
        if (merger != null)
        {
            merger.CardAppeared -= OnCardAppeared;
            merger.Merged -= OnMerged;
            merger.WrongCombo -= OnWrongCombo;
        }
    }

    void Update()
    {
        if (debugKeys && merger.Playing && Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
            merger.ForceMerge();
    }

    // ---------------- screens ----------------

    void ShowOnly(GameObject panel)
    {
        if (loginPanel) loginPanel.SetActive(panel == loginPanel);
        if (startPanel) startPanel.SetActive(panel == startPanel);
        if (hudPanel) hudPanel.SetActive(panel == hudPanel);
        if (endPanel) endPanel.SetActive(panel == endPanel);
    }

    // After sign in / sign up, and from the End screen's Back button
    public void ShowStart()
    {
        merger.Playing = false;
        ShowOnly(startPanel);

        var p = db.Current;
        if (p == null || welcomeText == null) return;
        welcomeText.text =
            $"Welcome, {p.email}!\n" +
            $"Orders served: {p.progress}/{orders.Count}\n" +
            (p.couponClaimed ? "Coupon: already claimed" : "Serve every order to win a coupon!");
    }

    // Start button
    public void StartGame()
    {
        if (db.Current == null)
        {
            ShowError("Please sign in first.");
            return;
        }

        completed = db.Current.progress;     // continue from saved progress
        if (completed >= orders.Count)       // finished before: play again from the start
        {
            completed = 0;
            db.ResetProgress();
        }

        ShowOnly(hudPanel);
        merger.Playing = true;
        LoadOrder();
    }

    void LoadOrder()
    {
        var order = orders[completed];
        merger.SetRecipe(order);

        orderText.text = $"Order {completed + 1}: {order.orderName}";
        hintText.text = "Scan these cards and bring them together:\n" +
                        string.Join(" + ", order.cards.ConvertAll(merger.DisplayName));
        serveButton.SetActive(false);
        UpdateProgress();
    }

    void UpdateProgress()
    {
        progressText.text = $"Served {completed}/{orders.Count}";
    }

    // ---------------- gameplay events ----------------

    void OnCardAppeared(string name)
    {
        Play(appearClip);
        Feedback($"{name} appeared!");
    }

    void OnMerged(Recipe order)
    {
        Play(mergeClip);
        serveButton.SetActive(true);
        hintText.text = "Tap SERVE to give it to the customer!";
        Feedback($"{order.orderName} is ready!");
    }

    void OnWrongCombo()
    {
        Play(wrongClip);
        Feedback("Oops! That's not part of this order.");
    }

    // Serve button: interacting with the combined AR object through UI
    public void Serve()
    {
        serveButton.SetActive(false);
        completed++;
        db.SaveProgress(completed);
        Play(serveClip);
        UpdateProgress();
        merger.ClearResult();

        if (completed >= orders.Count)
        {
            Feedback("All orders served!");
            StartCoroutine(EndAfter(1.5f));
        }
        else
        {
            Feedback($"Order served! ({completed}/{orders.Count})\nMove the cards apart for the next order.");
            LoadOrder();
        }
    }

    IEnumerator EndAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        EndGame();
    }

    void EndGame()
    {
        merger.Playing = false;
        ShowOnly(endPanel);
        Play(winClip);
        endText.text = "All orders served!\nThank you for helping at Ah Koon's coffee stall!";
        couponText.text = "Checking your coupon...";
        db.ClaimCoupon();
    }

    void OnCouponGiven()
    {
        couponText.text = "You earned a Ya Kun coupon!\n10% OFF your next Kaya Toast Set\n(Show this screen at the counter)";
    }

    void OnCouponAlreadyClaimed()
    {
        couponText.text = "This account has already claimed its coupon.\nThanks for playing again!";
    }

    // Back button on the End screen
    public void BackToStart() => ShowStart();

    // Log out button on the Start screen
    public void Logout()
    {
        merger.Playing = false;
        auth.SignOut();
        ShowOnly(loginPanel);
    }

    // ---------------- messages & sound ----------------

    void Feedback(string message)
    {
        if (!feedbackText) return;
        if (feedbackRoutine != null) StopCoroutine(feedbackRoutine);
        feedbackRoutine = StartCoroutine(ShowFor(feedbackText, message, 2.5f));
    }

    public void ShowError(string message)
    {
        if (!errorText) return;
        if (errorRoutine != null) StopCoroutine(errorRoutine);
        errorRoutine = StartCoroutine(ShowFor(errorText, message, 3f));
    }

    IEnumerator ShowFor(TMP_Text text, string message, float seconds)
    {
        text.text = message;
        text.gameObject.SetActive(true);
        yield return new WaitForSeconds(seconds);
        text.gameObject.SetActive(false);
    }

    void Play(AudioClip clip)
    {
        if (sfx && clip) sfx.PlayOneShot(clip);
    }
}
