using UnityEngine;
using UnityEngine.UI;


public class Area : MonoBehaviour
{
    [SerializeField] private TypePos _TypePos;
    [SerializeField] private bool _zone_lock = false;

    [SerializeField] private Image _lock_visu;
    [SerializeField] private Image _effect_visu;

    private GameObject _carte_in;

    public GameObject GetCardInZone()
    {
        return _carte_in;
    }

    public bool GetFree(TypePos cardTypePos)
    {
        if (_zone_lock) return false;
        if (_carte_in == null) return true;

        return
            cardTypePos == TypePos.mid ||
            (cardTypePos == TypePos.lon && (int)_TypePos > 0) ||
            (cardTypePos == TypePos.cac && (int)_TypePos < 2);
    }
    public void Hover()
    {
        eventmanager.AreaHover?.Invoke(this.gameObject);
    }
    public void Unhover()
    {
        eventmanager.AreaUnhover?.Invoke(this.gameObject);
    }
}
