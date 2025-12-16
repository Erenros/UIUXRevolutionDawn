using UnityEngine;

public class boutonnextturn : MonoBehaviour
{

    public void Hover()
    {

    }
    public void Unhover()
    {

    }

    public void Click()
    {
        eventmanager.NextTurnPress?.Invoke();
    }
}
