// MergeDemo.cs  —  Ideation POC: two cards (Toast + Coffee), bring them close to merge
// Unity 6 "AR Mobile" template (AR Foundation 6.x)
// IMPORTANT: leave "Tracked Image Prefab" on the AR Tracked Image Manager EMPTY,
// this script spawns the models itself.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MergeDemo : MonoBehaviour
{
    [SerializeField] ARTrackedImageManager imageManager;

    [Header("Cards (names must match the Reference Image Library)")]
    [SerializeField] string cardA = "Toast";
    [SerializeField] GameObject prefabA;
    [SerializeField] string cardB = "Coffee";
    [SerializeField] GameObject prefabB;

    [Header("Merge")]
    [SerializeField] GameObject mergedPrefab;    // shown after merging (e.g. breakfast set)
    [SerializeField] GameObject effectPrefab;    // particle burst
    [SerializeField] float mergeDistance = 0.15f; // metres between card centres

    readonly Dictionary<string, ARTrackedImage> images = new();
    readonly Dictionary<string, GameObject> models = new();
    bool merged;

    void OnEnable()  => imageManager.trackablesChanged.AddListener(OnChanged);
    void OnDisable() => imageManager.trackablesChanged.RemoveListener(OnChanged);

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        // Card seen for the first time -> spawn its model on top of it
        foreach (var img in args.added)
        {
            string n = img.referenceImage.name;
            if (string.IsNullOrEmpty(n)) continue;
            GameObject prefab = n == cardA ? prefabA : n == cardB ? prefabB : null;
            if (prefab == null) continue;

            images[n] = img;
            models[n] = Instantiate(prefab, img.transform);
            Debug.Log($"{n} appeared");
        }

        // Hide the model when its card leaves the camera view
        foreach (var img in args.updated)
        {
            string n = img.referenceImage.name;
            if (string.IsNullOrEmpty(n)) continue; // image not in our library (e.g. XR Simulation markers)
            if (models.TryGetValue(n, out var m))
                m.SetActive(!merged && img.trackingState == TrackingState.Tracking);
        }
    }

    void Update()
    {
        if (merged || !IsTracking(cardA) || !IsTracking(cardB)) return;

        Vector3 a = images[cardA].transform.position;
        Vector3 b = images[cardB].transform.position;
        if (Vector3.Distance(a, b) > mergeDistance) return;

        // Merge!
        merged = true;
        models[cardA].SetActive(false);
        models[cardB].SetActive(false);

        Vector3 mid = (a + b) / 2f;
        if (effectPrefab) Instantiate(effectPrefab, mid, Quaternion.identity);
        if (mergedPrefab)
        {
            var result = Instantiate(mergedPrefab, images[cardA].transform);
            result.transform.position = mid;
        }
        Debug.Log("Merged!");
    }

    bool IsTracking(string n) =>
        images.TryGetValue(n, out var img) && img != null &&
        img.trackingState == TrackingState.Tracking;
}
