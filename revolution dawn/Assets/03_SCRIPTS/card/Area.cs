using UnityEngine;
using UnityEngine.UI;

public enum Type
{
    cac,
    mid,
    lon
}

public class Area : MonoBehaviour
{
    [SerializeField] private Type _type;
    [SerializeField] private bool _zone_lock = false;

    [SerializeField] private Image _lock_visu;
    [SerializeField] private Image _effect_visu;

    private GameObject _carte_in;

    public GameObject GetCardInZone()
    {
        return _carte_in;
    }

    public bool GetFree(Type cardType)
    {
        if (_zone_lock) return false;
        if (_carte_in == null) return true;

        return
            cardType == Type.mid ||
            (cardType == Type.lon && (int)_type > 0) ||
            (cardType == Type.cac && (int)_type < 2);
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
