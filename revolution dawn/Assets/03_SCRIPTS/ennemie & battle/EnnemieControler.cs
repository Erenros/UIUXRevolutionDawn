using System.Collections;
using UnityEngine;

public class EnnemieControler : MonoBehaviour
{
    [SerializeField] private Model _data;
    [SerializeField] private View _view;

    private void Start()
    {

        _view.UpdateInfoE_mana(_data.GetMana(), _data.GetMana());
    }
    
    public IEnumerator EnnemiePlay()
    {

        yield return new WaitForSeconds(1.5f);
        _data.SetrestE(_data.GetMana());
        int breaker = 0;
        int try_compte = 0;
        while (_data.GetPlateauManager().PlateauFullE() || breaker<100)
        {
            CardType new_card = _data.GetCardManager().GetRandomCard(_data.GetrestE());
            if (new_card != null)
            {
                PlateauManager plateau = _data.GetPlateauManager();
                if (plateau.GetRandomArea(new_card.GetTypePos(), out var area))
                {
                    PlaceCrad(new_card, area);
                    yield return new WaitForSeconds(0.15f);
                }
            }
                try_compte++;


            if (_data.GetrestE() <= 0) 
                break;
            breaker++;
        }
    }
    private void PlaceCrad(CardType card,Area area)
    {
        _data.SetrestE(_data.GetrestE() - card.GetMana());
        GameObject newobj = Instantiate(_data.GetCardPrefab(),area.gameObject.transform);
        if (newobj.TryGetComponent<Carte>(out var s))
        {
            s.carde_type = card;
        }

        if (_view != null) _view.CreateCard(newobj);

        area.DropCard(s);
        s.MoveToParent(area.gameObject);
        s.Lock();
        _data.AddCardInPlat(s.gameObject);
        s.PlaySpawn();

    }
}
