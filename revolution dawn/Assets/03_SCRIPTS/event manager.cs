using System;
using Unity.VisualScripting;
using UnityEngine;

public static class eventmanager 
{
    public static Action<GameObject> CarteHover;
    public static Action<GameObject> CarteUnhover;
    public static Action<int, int> AddCard;
    public static Action<GameObject> DestroyCard;

}
