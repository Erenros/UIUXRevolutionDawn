using System.IO.Enumeration;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;


public struct Element_Inv
{
    public GameObject obj;
    public GameObject parent;
}


public enum TypePos
{
    cac,
    mid,
    lon
}

public enum Capa
{
    None,
    Boost_att,
    boost_vie,
    Rage,
    Rampare,
    Pyromane,
    Venimeux,
    Vol_vie,
}

public enum Turn
{
    Player,
    Ennemi,
    Battle
}

public struct sound
{
    public string name;
    public AudioClip audio;
}