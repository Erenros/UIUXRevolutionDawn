using UnityEngine;
using System.Collections.Generic;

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
        while (_data.GetPlateauManager().PlateauFullE())
        {

        }
    }
}
