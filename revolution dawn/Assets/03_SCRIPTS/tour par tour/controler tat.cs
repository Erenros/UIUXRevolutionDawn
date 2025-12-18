using System.Threading;
using Unity.VisualScripting;
using UnityEditorInternal;
using UnityEngine;

public class controlertat : MonoBehaviour
{
    [SerializeField] private Model _data;
    [SerializeField] private boutonnextturn _next_bouton;
    [SerializeField] private ControllerCard _control_crad;
    [SerializeField] private EnnemieControler _controler_ennemie;
    [SerializeField] private BattleControler _battle_controler;

    private Turn _turn = Turn.Battle;

    private bool _player_turn;
    private void Start()
    {
        eventmanager.NextTurn += NextTurn;
        _next_bouton.SetTimer(_data.GetTimeToPlay());
    }
    private void OnDestroy()
    {
        eventmanager.NextTurn -= NextTurn;
    }

    private void NextTurn()
    {
        switch (_turn)
        {
            case Turn.Player:
                _turn = Turn.Ennemi;
                break;
            case Turn.Ennemi:
                _turn = Turn.Battle;
                break;
            case Turn.Battle:
                _turn = Turn.Player;
                break;
        }
        NewTurn();
    }

    private void NewTurn()
    {
        switch (_turn)
        {
            case Turn.Player:
                Debug.Log("player");
                _player_turn = !_player_turn;
                _control_crad.SetPlayerTurn(_player_turn);
                _next_bouton.SetActiv(_player_turn);
                break;
            case Turn.Ennemi:
                Debug.Log("ennemie");
                _controler_ennemie.EnnemiePlay();
                break;
            case Turn.Battle:
                Debug.Log("battle");
                break;
        }
    }

    public void activationt()
    {
        NextTurn();
    }
}

