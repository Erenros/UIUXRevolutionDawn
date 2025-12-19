using UnityEngine;

public class controlertat : MonoBehaviour
{
    [SerializeField] private Model _data;
    [SerializeField] private boutonnextturn _next_bouton;
    [SerializeField] private ControllerCard _control_crad;
    [SerializeField] private EnnemieControler _controler_ennemie;
    [SerializeField] private BattleControler _battle_controler;
    [SerializeField] private AudioSource _playerTurnSource;
    [SerializeField] private AudioSource _ennemieTurnSource;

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
                _data.GetTrans().PlayAnima("enemy turn");
                break;
            case Turn.Ennemi:
                _turn = Turn.Battle;
                _data.GetTrans().PlayAnima("Battle !");
                break;
            case Turn.Battle:
                _turn = Turn.Player;
                _data.GetTrans().PlayAnima("your turn");
                break;
        }
        NewTurn();
    }

    private void NewTurn()
    {
        switch (_turn)
        {
            case Turn.Player:
                _control_crad.SetPlayerTurn(true);
                _next_bouton.SetActiv();
                break;
            case Turn.Ennemi:
                _control_crad.SetPlayerTurn(false);
                _next_bouton.SetDesactiv();
                StartCoroutine(_controler_ennemie.EnnemiePlay());
                break;
            case Turn.Battle:
                break;
        }
    }

    public void activationt()
    {
        NextTurn();
    }
    private void PlaySoundInStatTurn()
    {
        if (_player_turn)
        {
            if (_playerTurnSource != null) _playerTurnSource.Play();
        }
        else
        {
            if (_ennemieTurnSource != null) _ennemieTurnSource.Play();
        }
    }
}

