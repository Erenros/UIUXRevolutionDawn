using UnityEngine;

public class boutonnextturn : MonoBehaviour
{

    public void Hover()
    {
        // visu
    }
    public void Unhover()
    {
        // visu
    }

    public void Click()
    {
        eventmanager.NextTurnPress?.Invoke();
    }
}
