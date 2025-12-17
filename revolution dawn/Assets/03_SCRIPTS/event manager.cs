using System;
using Unity.VisualScripting;
using UnityEngine;

public static class eventmanager 
{
    public static Action<Carte> CarteHover;
    public static Action<Carte> CarteUnhover;

    public static Action<Area> AreaHover;
    public static Action<Area> AreaUnhover;

    public static Action NextTurn;

    public static Action<int, int> AddCard;
    public static Action<GameObject> DestroyCard;

    public static Action EndTime;

}
