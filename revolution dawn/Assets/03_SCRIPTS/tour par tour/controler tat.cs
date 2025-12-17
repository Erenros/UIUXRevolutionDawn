using System.Threading;
using UnityEditorInternal;
using UnityEngine;

public class controlertat : MonoBehaviour
{
    [SerializeField] private Model _data;
    [SerializeField] private boutonnextturn _next_bouton;
    [SerializeField] private ControllerCard _control_crad;

    private bool _player_turn;
    private void Start()
    {
        eventmanager.NextTurn += EnnemieTurn;
        _next_bouton.SetTimer(_data.GetTimeToPlay());
    }
    private void OnDestroy()
    {
        eventmanager.NextTurn -= EnnemieTurn;
    }

    private void NextTurn()
    {
        _player_turn = !_player_turn;
        _control_crad.SetPlayerTurn(_player_turn);
        _next_bouton.SetActiv(_player_turn);
    }

    private void EnnemieTurn()
    {
        NextTurn();
        // visu Ennemie Turn 


    }

    public void activationt()
    {
        NextTurn();
    }
}

