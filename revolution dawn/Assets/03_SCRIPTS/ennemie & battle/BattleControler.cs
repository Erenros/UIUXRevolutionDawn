using UnityEngine;

public class BattleControler : MonoBehaviour
{
    [SerializeField] private Model _data;
    [SerializeField] private View _view;
    void Start()
    {
        _data.SetLifeE(_data.GetLifeMaxE());
        _data.SetLifeP(_data.GetLifeMaxP());
        _view.UpdateInfoE_life(_data.GetLifeE(), _data.GetLifeMaxE());
        _view.UpdateInfoJ_life(_data.GetLifeP(), _data.GetLifeMaxP());
    }
}
