using UnityEngine;
using UnityEngine.UI;

public class managertimer : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private Color _color_normale;
    [SerializeField] private Color _color_danger;

    public void UpdateBar(float p)
    {
        if (p < 0.2)
            _image.color = _color_danger;
        else
            _image.color = _color_normale;
        _image.fillAmount = p;
    }
}
