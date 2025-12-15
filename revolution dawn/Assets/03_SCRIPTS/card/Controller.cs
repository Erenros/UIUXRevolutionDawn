using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class Controller : MonoBehaviour
{
    [SerializeField] private InputActionReference _mouse;
    [SerializeField] private InputActionReference _click;

    [SerializeField] private Model _data;
    [SerializeField] private View _view;

    [SerializeField] private int _drag_distance;

    private GameObject _hover;
    private GameObject _drag_card;

    private Vector2 _mousePos;
    private Vector2 _distannce_drag;

    private int _index = 0;

    private bool _draging = false;
    private bool _click_check = false;




    private void Start()
    {
        eventmanager.CarteHover += CardHover;
        eventmanager.CarteUnhover += CardUnhover;

        eventmanager.AreaHover += AreaHover;
        eventmanager.AreaUnhover += AreaUnhover;

        _mouse.action.performed += UpdateMousPos;

        _click.action.started += Click;
        _click.action.canceled += UnClick;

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
        if (_click_check && !_draging)
        {
            if (_hover == null)
            {
                _click_check = false;
                if (_draging) DropCard();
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
        GameObject newobj = Instantiate(_data.GetCardPrefab());
        newobj.name = $"{ _index}";
        if (newobj.TryGetComponent<Carte>(out var compo))
        {
            _index++;
            NewCard(compo);
        }
        if (_view != null) _view.CreateCard(newobj);
        AddInv(newobj);
        UpdateInv();
    }

    private void NewCard(Carte carte)
    {
        carte._name = "shield Man";
        carte._life = "5";
        carte._attaque = "1";
        carte._mana = "2";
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
            c.SetParent(e.parent);
            c.MoveToParent(_data.GetCardParentVisu());
            c.SetRotation(Quaternion.Euler(0, 0, -(ecart * index - 0.5f) * _data.GetRotaInvMult()));


            index++;
        }
    }




    public void CardHover(GameObject card)
    {
        if(_draging) return;
        _hover = card;
        card.transform.SetParent(_data.GetHoverParent().transform);
    }
    public void CardUnhover(GameObject card)
    {

        if (_hover != card) return;
        card.transform.SetParent(_data.GetCardParentVisu().transform);
        card.transform.SetParent(_data.GetParent(card).transform);
        _hover = null;
    }

    private void Click(InputAction.CallbackContext ctx)
    {
        if (_hover == null) return;
        _click_check = true;
        _distannce_drag = _mousePos;
        if (_hover.TryGetComponent<Carte>(out var compo))
            compo.Select();     
    }

    private void UnClick(InputAction.CallbackContext ctx)
    {
        _click_check = false;
        if (_draging) DropCard();

    }




    private void DragCard()
    {
        if(_hover == null) return; 
        _draging = true;
        _drag_card = _hover;

        _drag_card.transform.SetParent(_data.GetCardMove().transform);
        if (_drag_card.TryGetComponent<Carte>(out var c))
            c.Drag();

    }
    private void DropCard()
    {
        if(_drag_card == null) return;
        if (VerifDropPos())
        {

        }
        else
        {
            _draging = false;
            if (_drag_card.TryGetComponent<Carte>(out var c))
                c.Drop();
            _drag_card = null;
        }
    }
    private bool VerifDropPos()
    {
        return false;
    }

    public void AreaHover(GameObject area)
    {
        Debug.Log("enter zone hover");
    }
    public void AreaUnhover(GameObject area)
    {
        Debug.Log("exit zone hover");
    }

}
