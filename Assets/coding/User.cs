using System;

// Saved in Firebase Realtime Database at users/{uid}
// (email + password themselves are handled by Firebase Authentication, NOT stored here)
//
// users/{uid}
//   email:         "alex@gmail.com"
//   progress:      2        // orders completed so far (0 - 5)
//   couponClaimed: false    // has this account received its coupon?

[Serializable]
public class PlayerData
{
    public string email;
    public int progress;
    public bool couponClaimed;

    public PlayerData() { }

    public PlayerData(string email)
    {
        this.email = email;
        progress = 0;
        couponClaimed = false;
    }
}
