using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PlayerData
    {
    public PlayerInfo info;
    public PlayerStatus status;
    public PlayerWear wear;
    public PlayerObjects objects;

    public PlayerData() { }

    public PlayerData(PlayerInfo info, PlayerStatus status, PlayerWear wear, PlayerObjects objects)
    {
        this.info = info;
        this.status = status;
        this.wear = wear;
        this.objects = objects;
    }

    public void DisplayUserInfo()
    {
        ;
    }
}

// "info"
[System.Serializable]
public class PlayerInfo
{
    public string name;
    public string favoriteThing;
    public int age;
    public string gender;

    public PlayerInfo() { }

    public PlayerInfo(string name, string favoriteThing, int age, string gender)
    {
        this.name = name;
        this.favoriteThing = favoriteThing;
        this.age = age;
        this.gender = gender;
    }
}

//status
[System.Serializable]
public class PlayerStatus
{
    public int Health;
    public int Stamina;
    public int Hunger;
    public int Thirst;

    public PlayerStatus() { }
    public PlayerStatus(int health, int stamina, int hunger, int thirst)
    {
        this.Health = health;
        this.Stamina = stamina;
        this.Hunger = hunger;
        this.Thirst = thirst;
    }
}

//wear
[System.Serializable]
public class PlayerWear
{
    public string hairColor;
    public string head;
    public string body;
    public string legs;
    public string feet;
    public bool defence;   

    public PlayerWear() { }

    public PlayerWear(string hairColor, string head, string body, string legs, string feet, bool defence)
    {
        this.hairColor = hairColor;
        this.head = head;
        this.body = body;
        this.legs = legs;
        this.feet = feet;
        this.defence = defence;
    }
}

//objects
[System.Serializable]
public class PlayerObjects
{
    public List<string> quickBar = new List<string>();
    public List<string> bag = new List<string>();

    public PlayerObjects() { }

    public PlayerObjects(List<string> quickBar, List<string> bag)
    {
        this.quickBar = quickBar;
        this.bag = bag;
    }
}