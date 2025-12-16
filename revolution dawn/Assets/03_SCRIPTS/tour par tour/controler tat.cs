using System.Threading;
using UnityEngine;

public class controlertat : MonoBehaviour
{

    private void Start()
    {
        eventmanager.NextTurnPress += NextTurn;
    }

    private void NextTurn()
    {
        Debug.Log("next turn");
    }
}
