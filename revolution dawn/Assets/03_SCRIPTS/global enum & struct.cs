using Unity.VisualScripting;
using UnityEngine;


public struct Element_Inv
{
    public GameObject obj;
    public GameObject parent;
}

public struct card
{
    public string name;
    public string background;
    public string description;
    public int life;
    public int attaque;
    public int mana;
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