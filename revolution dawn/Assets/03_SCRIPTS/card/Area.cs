using UnityEngine;
using UnityEngine.UI;


public class Area : MonoBehaviour
{
    [SerializeField] private TypePos _TypePos;
    [SerializeField] private bool _zone_lock = false;
    [SerializeField] private bool _zone_ennemie = false;

    [SerializeField] private Image _lock_visu;
    [SerializeField] private Image _effect_visu;

    private Carte _carte_in;

    public bool GetCardInZone(out Carte c)
    {
        if (_carte_in == null)
        {
            c = null;
            return false;
        }
        c = _carte_in;
        return true;
    }


    public void DropCard(Carte card) { _carte_in = card; }

    public bool GetFree()
    {
        if (_carte_in == null) return true;
        return false;
    }
    public bool GetFree(TypePos cardTypePos)
    {
        if (_zone_ennemie) return false;
        if (_zone_lock) return false;
        if (_carte_in != null) return false;

        return
            cardTypePos == TypePos.mid ||
            (cardTypePos == TypePos.lon && (int)_TypePos > 0) ||
            (cardTypePos == TypePos.cac && (int)_TypePos < 2);
    }
    public void Hover()
    {
        eventmanager.AreaHover?.Invoke(this);
    }
    public void Unhover()
    {
        eventmanager.AreaUnhover?.Invoke(this);
    }
}
