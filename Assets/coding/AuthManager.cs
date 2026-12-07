using System;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using TMPro;
using UnityEngine;

public class AuthManager : MonoBehaviour
{
    FirebaseAuth auth;
    public TMP_InputField EmailInput;
    public TMP_InputField PasswordInput;
    public MyDatabase myDatabase;

    [Tooltip("Text on the login screen that shows status / error messages (optional)")]
    public TMP_Text statusText;

    bool firebaseReady = false;
    bool busy = false;

    // ---------------- buttons ----------------

    public void SignUp()
    {
        Debug.Log("[Auth] SignUp button clicked");
        if (!CanSend()) return;

        string email = EmailInput.text.Trim();
        string password = PasswordInput.text;
        busy = true;
        Show("Creating account...");

        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            busy = false;
            if (task.IsCanceled || task.IsFaulted)
            {
                Show(FriendlyError(task.Exception));
                Debug.LogError("Sign up failed: " + task.Exception);
                return;
            }

            FirebaseUser newUser = task.Result.User;
            Debug.LogFormat("Firebase user created successfully: {0} ({1})", newUser.Email, newUser.UserId);
            Show("Account created!");

            myDatabase.SetUser(newUser.UserId);
            myDatabase.CreatePlayer();
        });
    }

    public void SignIn()
    {
        Debug.Log("[Auth] SignIn button clicked");
        if (!CanSend()) return;

        string email = EmailInput.text.Trim();
        string password = PasswordInput.text;
        busy = true;
        Show("Signing in...");

        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            busy = false;
            if (task.IsCanceled || task.IsFaulted)
            {
                Show(FriendlyError(task.Exception));
                Debug.LogError("Sign in failed: " + task.Exception);
                return;
            }

            FirebaseUser user = task.Result.User;
            Debug.LogFormat("Signed in: {0} ({1})", user.Email, user.UserId);
            Show("Signed in!");

            myDatabase.SetUser(user.UserId);
            myDatabase.ReadPlayer();
        });
    }

    public void SignOut()
    {
        Debug.Log("[Auth] SignOut button clicked");
        if (!firebaseReady) return;

        auth.SignOut();
        EmailInput.text = "";
        PasswordInput.text = "";
        myDatabase.ClearUser();
        Show("Signed out.");
        Debug.Log("Signed out.");
    }

    // ---------------- checks & messages ----------------

    bool CanSend()
    {
        if (!firebaseReady)
        {
            Show("Still connecting to the server... please wait a moment.");
            return false;
        }
        if (busy) return false;   // ignore double taps while waiting

        if (string.IsNullOrWhiteSpace(EmailInput.text))
        {
            Show("Please enter your email.");
            return false;
        }
        if (PasswordInput.text.Length < 6)
        {
            Show("Password must be at least 6 characters.");
            return false;
        }
        return true;
    }

    string FriendlyError(AggregateException e)
    {
        if (e != null)
        {
            foreach (var inner in e.Flatten().InnerExceptions)
            {
                if (inner is FirebaseException fe)
                {
                    switch ((AuthError)fe.ErrorCode)
                    {
                        case AuthError.InvalidEmail:          return "That email address is not valid.";
                        case AuthError.EmailAlreadyInUse:     return "This email is already registered. Try Sign In.";
                        case AuthError.WeakPassword:          return "Password is too weak (at least 6 characters).";
                        case AuthError.WrongPassword:         return "Wrong password. Please try again.";
                        case AuthError.UserNotFound:          return "No account with this email. Try Sign Up.";
                        case AuthError.InvalidCredential:     return "Email or password is incorrect.";
                        case AuthError.NetworkRequestFailed:  return "No internet connection. Please check your network.";
                        case AuthError.TooManyRequests:       return "Too many attempts. Please wait and try again.";
                    }
                    // With Firebase "email enumeration protection" on, a wrong email/password
                    // comes back as a generic "internal error"
                    if (fe.Message.ToLower().Contains("internal error"))
                        return "Email or password is incorrect, or this account doesn't exist yet. Try Sign Up.";
                }
            }
        }
        return "Something went wrong. Please try again.";
    }

    void Show(string message)
    {
        if (!string.IsNullOrEmpty(message)) Debug.Log("[Auth] " + message);
        if (statusText) statusText.text = message;
    }

    // ---------------- Firebase setup ----------------

    void Awake()
    {
        Show("Connecting...");
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Show("Could not start Firebase on this device.");
                Debug.LogError("Firebase init failed: " + task.Exception);
                return;
            }

            if (task.Result == DependencyStatus.Available)
            {
                auth = FirebaseAuth.DefaultInstance;
                firebaseReady = true;
                Show("");
                Debug.Log("Firebase is ready.");
            }
            else
            {
                Show("Firebase not available on this device: " + task.Result);
                Debug.LogError("Could not resolve all Firebase dependencies: " + task.Result);
            }
        });
    }

    void OnDestroy()
    {
        auth = null;
    }
}
