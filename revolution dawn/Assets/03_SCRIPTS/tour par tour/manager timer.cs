using UnityEngine;
using UnityEngine.UI;

public class managertimer : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private Gradient _gradient;
    private bool _active = false;
    private float _full_time;
    private float _timer;

    public void UpdateBar()
    {
        float t = _timer/_full_time;
        _image.color = _gradient.Evaluate(t);
        _image.fillAmount = t;
    }

    public void Init(float f)
    {
        Debug.Log("start time");
        _active = true;
        _full_time = f;
        _timer = f;
    }

    private void Update()
    {
        if (!_active) return;
        _timer -= Time.deltaTime;
        if (_timer < 0)
        {
            _timer = 0;
            _active = false;
            End();
        }
        UpdateBar();
    }

    private void End()
    {
        eventmanager.EndTime?.Invoke();
    }
    public void ResetTimer()
    {
        _timer = _full_time;
        _active = false;
        UpdateBar();
    }
}
