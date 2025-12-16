using System.Threading;
using UnityEngine;

public class controlertat : MonoBehaviour
{
    [SerializeField] private managertimer _m_timer;
    [SerializeField] private ControllerCard _control_crad;

    private bool _player_turn;
    private void Start()
    {
        eventmanager.NextTurnPress += NextTurn;
    }

    private void NextTurn()
    {
        Debug.Log("next turn");
    }
}
