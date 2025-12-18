using UnityEngine;

public class boutonnextturn : MonoBehaviour
{
    [SerializeField] private managertimer _time_mana;
    private bool _active = false;
    private float _time = 0;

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
        // visu
    }
    public void Unhover()
    {
        // visu
    }

    public void Click()
    {
        if (!_active)return;
        TimeOver();
    }

    public void SetActiv(bool etat)
    {
        _active = etat;
        if (etat)
        {
            _time_mana.Init(_time);
        }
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
