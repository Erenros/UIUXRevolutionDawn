using System;
using Unity.VisualScripting;
using UnityEngine;

public static class eventmanager 
{
    public static Action<Carte> CarteHover;
    public static Action<Carte> CarteUnhover;

    public static Action<GameObject> AreaHover;
    public static Action<GameObject> AreaUnhover;

    public static Action<int, int> AddCard;
    public static Action<GameObject> DestroyCard;

}
