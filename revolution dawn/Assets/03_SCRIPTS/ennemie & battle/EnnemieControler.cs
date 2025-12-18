using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class EnnemieControler : MonoBehaviour
{
    [SerializeField] private Model _data;
    [SerializeField] private View _view;

    private void Start()
    {

        _view.UpdateInfoE_mana(_data.GetMana(), _data.GetMana());
    }
    public void EnnemiePlay()
    {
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
                    PlaceCrad(new_card, area);
            }
                try_compte++;


            if (_data.GetrestE() <= 0) 
                return;
            breaker++;
        }
    }
    private void PlaceCrad(CardType card,Area area)
    {
        Debug.Log($"{card.GetTypePos()} : {area.name}");
        _data.SetrestE(_data.GetrestE() - card.GetMana());
    }
}
