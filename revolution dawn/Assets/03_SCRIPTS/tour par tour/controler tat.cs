using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class controlertat : MonoBehaviour
{
    [SerializeField] private Model _data;
    [SerializeField] private boutonnextturn _next_bouton;
    [SerializeField] private ControllerCard _control_crad;

    [SerializeField] private AudioSource _playerTurnSource;
    [SerializeField] private AudioSource _ennemieTurnSource;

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
        PlaySoundInStatTurn();
    }

    private void EnnemieTurn()
    {
        NextTurn();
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