using System;
using System.Collections.Generic;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;
using UnityEngine.Events;

// Ya Kun AR - saves each account's progress and coupon status
// AuthManager calls: SetUser(uid) -> CreatePlayer() (sign up) / ReadPlayer() (sign in), ClearUser() (sign out)
// Game calls:        SaveProgress(n) after each order, ClaimCoupon() at the end
public class MyDatabase : MonoBehaviour
{
    const string DbUrl = "https://itd-dda-pw-default-rtdb.asia-southeast1.firebasedatabase.app/";
    public const int TotalOrders = 5;

    [Header("Events - hook your UI here")]
    public UnityEvent onPlayerLoaded;          // data ready after sign up / sign in
    public UnityEvent onCouponGiven;           // coupon given for the first time
    public UnityEvent onCouponAlreadyClaimed;  // this account already got a coupon before
    public UnityEvent<string> onError;         // user-friendly error message

    public PlayerData Current { get; private set; }

    DatabaseReference userRef;

    // ---------------- account ----------------

    public void SetUser(string uid)
    {
        if (userRef != null) userRef.ValueChanged -= HandleValueChanged;

        userRef = FirebaseDatabase.GetInstance(DbUrl).RootReference.Child("users").Child(uid);
        userRef.ValueChanged += HandleValueChanged;   // real-time updates
        Debug.Log("Now using player: " + uid);
    }

    public void ClearUser()
    {
        if (userRef != null) userRef.ValueChanged -= HandleValueChanged;
        userRef = null;
        Current = null;
        Debug.Log("Database user cleared.");
    }

    void OnDestroy()
    {
        if (userRef != null) userRef.ValueChanged -= HandleValueChanged;
    }

    // After sign up: create a new save
    public void CreatePlayer()
    {
        if (!CheckUser()) return;

        var authUser = FirebaseAuth.DefaultInstance.CurrentUser;
        Current = new PlayerData(authUser != null ? authUser.Email : "");

        userRef.SetRawJsonValueAsync(JsonUtility.ToJson(Current)).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Fail("Could not create your profile. Please check your internet connection.", task.Exception);
                return;
            }
            Debug.Log("New player created: " + Current.email);
            onPlayerLoaded?.Invoke();
        });
    }

    // After sign in: load the save (creates one if it doesn't exist)
    public void ReadPlayer()
    {
        if (!CheckUser()) return;

        userRef.GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Fail("Could not load your progress. Please try again.", task.Exception);
                return;
            }
            if (!task.Result.Exists)
            {
                CreatePlayer();
                return;
            }

            Current = JsonUtility.FromJson<PlayerData>(task.Result.GetRawJsonValue());
            Debug.Log($"Loaded {Current.email}: progress {Current.progress}/{TotalOrders}, coupon claimed: {Current.couponClaimed}");
            onPlayerLoaded?.Invoke();
        });
    }

    // ---------------- game ----------------

    // Call after each completed order, e.g. SaveProgress(3)
    public void SaveProgress(int ordersCompleted)
    {
        if (!CheckUser() || Current == null) return;

        Current.progress = Mathf.Clamp(ordersCompleted, 0, TotalOrders);
        var updates = new Dictionary<string, object> { ["progress"] = Current.progress };

        userRef.UpdateChildrenAsync(updates).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
                Fail("Your progress could not be saved. Please check your connection.", task.Exception);
            else
                Debug.Log($"Progress saved: {Current.progress}/{TotalOrders}");
        });
    }

    // Call when all orders are done. Each account can only get one coupon.
    public void ClaimCoupon()
    {
        if (!CheckUser() || Current == null) return;

        if (Current.couponClaimed)
        {
            onCouponAlreadyClaimed?.Invoke();
            return;
        }
        if (Current.progress < TotalOrders)
        {
            onError?.Invoke($"Complete all {TotalOrders} orders to unlock your coupon!");
            return;
        }

        var updates = new Dictionary<string, object> { ["couponClaimed"] = true };
        userRef.UpdateChildrenAsync(updates).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Fail("Could not give your coupon. Please try again.", task.Exception);
                return;
            }
            Current.couponClaimed = true;
            Debug.Log("Coupon given.");
            onCouponGiven?.Invoke();
        });
    }

    // For testing / re-recording the demo: progress back to 0 (coupon status kept)
    public void ResetProgress() => SaveProgress(0);

    // ---------------- real-time listener ----------------

    // Fires whenever users/{uid} changes, including edits made in the Firebase console
    void HandleValueChanged(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError("Database error: " + args.DatabaseError.Message);
            return;
        }
        if (!args.Snapshot.Exists) return;

        Current = JsonUtility.FromJson<PlayerData>(args.Snapshot.GetRawJsonValue());
    }

    // ---------------- helpers ----------------

    bool CheckUser()
    {
        if (userRef != null) return true;
        Fail("Please sign in first.", null);
        return false;
    }

    void Fail(string message, Exception e)
    {
        Debug.LogError(message + (e != null ? "\n" + e : ""));
        onError?.Invoke(message);
    }
}
