using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

public class ControllerCard : MonoBehaviour
{
    [SerializeField] private InputActionReference _mouse;
    [SerializeField] private InputActionReference _click;

    [SerializeField] private Model _data;
    [SerializeField] private View _view;

    [SerializeField] private int _drag_distance;

    private GameObject _hover;
    private GameObject _drag_card;
    private GameObject _area_hover;
    private Carte _s_drag;
    private Area _area_target;

    private Vector2 _mousePos;
    private Vector2 _distannce_drag;

    private int _index = 0;

    private bool _click_check = false;
    private bool _player_turn = true;




    private void Start()
    {
        eventmanager.CarteHover += CardHover;
        eventmanager.CarteUnhover += CardUnhover;

        eventmanager.AreaHover += AreaHover;
        eventmanager.AreaUnhover += AreaUnhover;

        _mouse.action.performed += UpdateMousPos;

        _click.action.started += Click;
        _click.action.canceled += UnClick;

        _data.SetrestP(_data.GetMana());
        _view.UpdateInfoJ_mana(_data.GetrestP(), _data.GetMana());
        DropCardInv();
        SetPlayerTurn(false);
    }

    private void OnDestroy()
    {
        eventmanager.CarteHover -= CardHover;
        eventmanager.CarteUnhover -= CardUnhover;

        eventmanager.AreaHover -= AreaHover;
        eventmanager.AreaUnhover -= AreaUnhover;

        _mouse.action.performed -= UpdateMousPos;


        _click.action.started -= Click;
        _click.action.canceled -= UnClick;
    }

    private void UpdateMousPos(InputAction.CallbackContext ctx)
    {
        _mousePos = ctx.ReadValue<Vector2>();
    }

    private void Update()   
    {
        if (_click_check && _drag_card == null)
        {
            if (_hover == null)
            {
                _click_check = false;
                DropCard();
            }

            if (Mathf.Abs(Vector2.Distance(_mousePos, _distannce_drag)) > _drag_distance)
                DragCard();
        }
        if (_drag_card != null)
        {
            _drag_card.transform.position = _mousePos;
        }
    }

    public void AddCard()
	{
		if (_data.GetInvCarte().Count >= _data.GetHandMax()) return;
		GameObject newobj = Instantiate(_data.GetCardPrefab());
        // new create card
        if (newobj.TryGetComponent<Carte>(out var s))
        {
            s.carde_type = _data.GetCardManager().GetRandomCard();
        }

        if (_view != null) _view.CreateCard(newobj);
        AddInv(newobj);
        UpdateInv();
    }

    private void AddInv(GameObject obj)
    {
        Transform visu = _data.GetCardParentVisu().transform;
        GameObject parent = new GameObject("ParentInv_" + (_data.GetInvCarte().Count + 1));

        parent.transform.SetParent(visu, false);
        obj.transform.SetParent(visu, false);

        Element_Inv element = new Element_Inv();
        element.obj = obj;
        element.parent = parent;

        _data.AddInv(element);
        _view.UpdatCard(_data.GetInvCarte().Count);
    }

    private void UpdateInv()
    {
        int index = 1;
        int size = _data.GetInvCarte().Count;
        float ecart = 1f / (1 + size);
        SplineContainer spline = _data.GetCardParent();

        foreach (var e in _data.GetInvCarte())
        {
            float t = ecart * index;
            Vector3 posWorld = spline.transform.TransformPoint(spline.Spline.EvaluatePosition(t));

            e.parent.transform.position = posWorld;
            e.parent.transform.rotation = Quaternion.Euler(0, 0, -(ecart * index - 0.5f) * _data.GetRotaInvMult());


            Carte c = e.obj.GetComponent<Carte>();
            c.MoveToParent(e.parent);
            c.SetRotation(e.parent.transform.rotation);
            c.RotationMove();


            index++;
        }
    }
    private void DropCardInv()
    {
        StartCoroutine(DropCardRoutine());
    }

    private IEnumerator DropCardRoutine()
    {
        for (int i = 0; i < _data.GetCardNumberStart(); i++)
        {
            AddCard();
            UpdateInv();
            yield return new WaitForSeconds(0.1f);
        }
    }



    public void CardHover(Carte card)
    {
        if(_drag_card != null) return;
        _hover = card.gameObject;
        _s_drag = card;
        _s_drag.ReturnHoverEnter();
        card.transform.SetParent(_data.GetHoverParent().transform);
    }
    public void CardUnhover(Carte card)
    {

        if (_hover != card.gameObject) return;
        card.transform.SetParent(_data.GetCardParentVisu().transform);
        card.transform.SetParent(_data.GetParent(card.gameObject).transform);
        card.ReturnHoverExit();
        _hover = null;
    }

    private void Click(InputAction.CallbackContext ctx)
    {
        if (!_player_turn) return;
        if (_hover == null) return;
        if (_s_drag.GetLock()) return;
        if (_s_drag.carde_type.GetMana() > _data.GetrestP())
            NoMana();
        else
        {
            _click_check = true;
            _distannce_drag = _mousePos;
            _s_drag.Select();
        }
    
    }

    private void UnClick(InputAction.CallbackContext ctx)
    {
        _click_check = false;
        if (_drag_card != null) DropCard();

    }




    private void DragCard()
    {
        if(_hover == null) return; 
        _drag_card = _hover;

        _drag_card.transform.SetParent(_data.GetCardMove().transform);
        if (_drag_card.TryGetComponent<Carte>(out var c))
        {
            c.Drag();
            _s_drag = c;
        }

    }
    private void DropCard()
    {
        if(_drag_card == null) return;
        if (_area_hover != null)
        {
            DropArea();
            _drag_card = null;
        }
        else
        {
            _s_drag.Drop();
            _s_drag = null;
            _drag_card = null;
        }
    }

    public void AreaHover(Area area)
    {
        if (_s_drag == null) return;
        if (!area.GetFree(_s_drag.carde_type.GetTypePos()))
            return;
        _area_target = area;
        _area_hover = area.gameObject;

    }
    public void AreaUnhover(Area area)
    {
        if (_s_drag == null) return;
        if (area != _area_target) return;
        _area_hover = null; 
        _area_target = null;
    }

    public void DropArea()
    {
        _data.SetrestP(_data.GetrestP() - _s_drag.carde_type.GetMana());
        _view.UpdateInfoJ_mana(_data.GetrestP(), _data.GetMana());

        _s_drag.DropAnim();
        _area_target.DropCard(_s_drag);
        _s_drag.MoveToParent(_area_hover);
        _s_drag.Drop();
        _s_drag.Lock();
        _s_drag.SetRotation(Quaternion.identity);
        _data.AddCardInPlat(_s_drag.gameObject);
        Element_Inv e = _data.GetElement(_s_drag.gameObject);
        _data.RemoveInv(e);
        Destroy(e.parent);
        UpdateInv(); 
        _view.UpdatCard(_data.GetInvCarte().Count);
    }

    public void SetPlayerTurn(bool player_turn)
    {
        _player_turn = player_turn;
        if (!_player_turn) ForceDrop();
        else
        {
            _data.SetMana(_data.GetMana() + 1);
            _data.SetrestP(_data.GetMana());
            _view.UpdateInfoJ_mana(_data.GetrestP(), _data.GetMana());
        }
    }
    public void ForceDrop()
    {
        _click_check = false;
        _area_hover = null;
        if (_s_drag == null) return;
        DropCard();
    }
    public void NoMana()
    {
        // visu
    }

}
