using Firebase;
using Firebase.Auth;    //import sdk
using Firebase.Database;
using Firebase.Extensions;
using TMPro;
using UnityEngine;


public class AuthManager : MonoBehaviour
{
    Firebase.Auth.FirebaseAuth auth;
    public TMP_InputField EmailInput;
    public TMP_InputField PasswordInput;
    public MyDatabase myDatabase;
    public FirebaseApp app;
    bool firebaseReady = false;

    public void SignUp()
    {

        if(!firebaseReady)
        {
            Debug.LogError("Firebase is not ready yet. Please wait for initialization.");
            return;
        }

        Debug.Log("SignUp clicked: " + EmailInput.text);

        string email = EmailInput.text;
        string password = PasswordInput.text;
        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("CreateUserWithEmailAndPasswordAsync was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("CreateUserWithEmailAndPasswordAsync encountered an error: " + task.Exception);
                return;
            }
            // Firebase user has been created.
            Firebase.Auth.FirebaseUser newUser = task.Result.User;
            Debug.LogFormat("Firebase user created successfully: {0} ({1})",
                newUser.Email, newUser.UserId);

            myDatabase.SetUser(newUser.UserId);
            myDatabase.CreatePlayer();
        });
    }

    public void SignIn()
    {
        if (!firebaseReady)
        {
            Debug.LogError("Firebase is not ready yet. Please wait for initialization.");
            return;
        }

        string email = EmailInput.text;
        string password = PasswordInput.text;

        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                Debug.LogError("Sign in failed: " + task.Exception);
                return;
            }

            Firebase.Auth.FirebaseUser user = task.Result.User;
            Debug.LogFormat("Signed in: {0} ({1})", user.Email, user.UserId);

            myDatabase.SetUser(user.UserId);
            myDatabase.ReadPlayer();
        });
    }


    public void SignOut()
    {
        if (!firebaseReady) return;

        auth.SignOut();                 

        EmailInput.text = "";           
        PasswordInput.text = "";

        myDatabase.ClearUser();

        Debug.Log("Signed out.");
    }

    void InitializeFirebase()
    {
        auth = FirebaseAuth.DefaultInstance;
        firebaseReady = true;
        Debug.Log("Firebase is ready.");
    }

    void Awake()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                app = FirebaseApp.DefaultInstance;
                InitializeFirebase();
            }
            else
            {
                Debug.LogError("Could not resolve all Firebase dependencies: " + dependencyStatus);
            }
        });
    }

    void OnDestroy()
    {
        auth = null;
    }

}