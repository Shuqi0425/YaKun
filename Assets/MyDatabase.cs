using System.Collections;
using System.Collections.Generic;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;

public class MyDatabase : MonoBehaviour
{

    DatabaseReference databaseReference;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    public void SetUser(string uid)
    {
        if (databaseReference != null)
        {
            databaseReference.ValueChanged -= HandleValueChanged;
        }

        databaseReference = FirebaseDatabase
            .GetInstance("https://dda-20261019-261b7-default-rtdb.asia-southeast1.firebasedatabase.app")
            .RootReference.Child("users").Child(uid);

        databaseReference.ValueChanged += HandleValueChanged;
        Debug.Log("Now using player: " + uid);

    ///CreatePlayer();
    ///UpdatePlayer();
    ///ReadPlayer();
}

    public void ClearUser()
    {
        if (databaseReference != null)
        {
            databaseReference.ValueChanged -= HandleValueChanged;
            databaseReference = null;
        }
        Debug.Log("Database user cleared.");
    }

    void OnDestroy()
    {
        if (databaseReference != null)
        databaseReference.ValueChanged -= HandleValueChanged;
    }
    public void CreatePlayer()
    {
        PlayerData player = new PlayerData(
            new PlayerInfo("Steven", "cat", 19, "male"),
            new PlayerStatus(100, 100, 100, 60),
            new PlayerWear("black", "hat", "T-shirt", "jeans", "boots", true),
            new PlayerObjects(
            new List<string> { "axe", "boat", "knife", "scissors", "stone", "torch", "wood" },
            new List<string> { "box", "beef", "bread", "hoe" }
            )
        );

        string json = JsonUtility.ToJson(player);
        databaseReference.SetRawJsonValueAsync(json).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError("Failed to write player data: " + task.Exception);
            }
            else if (task.IsCompleted)
            {
                Debug.Log("Player data written to Firebase Realtime Database.");
            }
        });
    }

    public void ReadPlayer()
    {
        databaseReference.GetValueAsync().ContinueWithOnMainThread(task =>
    {
        if (task.IsFaulted)
        {
            // Handle the error...
            Debug.Log("some error");
        }
        else if (task.IsCompleted)
        {
            DataSnapshot snapshot = task.Result;
            if (!snapshot.Exists)
            {
                Debug.Log("Data does not exist.");
                return;
            }

            PlayerData p = JsonUtility.FromJson<PlayerData>(snapshot.GetRawJsonValue());
            {
                Debug.Log("Name: " + p.info.name + "  Health: " + p.status.Health);
            }
            // Do something with snapshot...
        }
    });
    }

    public void UpdatePlayer()
    {
        Dictionary<string, object> updates = new Dictionary<string, object>();
        updates["info/favoriteThing"] = "dog";
        updates["status/Health"] = 50;

        databaseReference.UpdateChildrenAsync(updates).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError("Failed to write player data: " + task.Exception);
            }
            else if (task.IsCompleted)
            {
                Debug.Log("Player data updated in Firebase Realtime Database.");
            }
        });
    }

    public void DeletePlayer()
    {
        databaseReference.RemoveValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError("Failed to write player data: " + task.Exception);
            }
            else if (task.IsCompleted)
            {
                Debug.Log("Player data deleted from Firebase Realtime Database.");
            }
        });
    }

    public void HandleValueChanged(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError("Database error: " + args.DatabaseError.Message);
            return;
        }
        if (!args.Snapshot.Exists)
        {
            Debug.Log("Data deleted: " + args.Snapshot.GetRawJsonValue());
            return;
        }
        else
        {
            Debug.Log("Data change.");
        }
    }
}