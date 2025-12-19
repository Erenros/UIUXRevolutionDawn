using TMPro;
using UnityEngine;

public class boutonnextturn : MonoBehaviour
{
    [SerializeField] private managertimer _time_mana;
    private bool _active = false;
    private float _time = 0;
    [SerializeField] private Animator _animator;

    private void Start()
    {
        eventmanager.EndTime += TimeOver;
    }
    private void OnDestroy()
    {
        eventmanager.EndTime -= TimeOver;
    }

    public void Hover()
    {
        if (_active)
        {
            _animator.Play("hovert");
        }
        else
        {
            _animator.Play("hoverf");
        }
    }
    public void Unhover()
    {
        if (_active)
        {
            _animator.Play("unhovert");
        }
        else
        {
            _animator.Play("unhoverf");
        }
    }

    public void Click()
    {
        if (!_active)return;
        TimeOver();
    }

    public void SetActiv()
    {
        _active = true;
        _time_mana.Init(_time);
        // visu
    }
    public void SetDesactiv()
    {
        _active = false;
        _time_mana.ResetTimer();
        // visu
    }

    private void TimeOver()
    {
        _time_mana.ResetTimer();
        eventmanager.NextTurn?.Invoke();
    }

    public void SetTimer(float time)
    {
        _time = time;
    }
}
