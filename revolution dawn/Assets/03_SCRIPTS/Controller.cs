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
    private GameObject _DragCard;
    private Vector2 _mousePos;
    private Vector2 _distannce_drag;

    private int _index = 0;

    private bool _draging = false;
    private bool _click_check = false;




    private void Start()
    {
        eventmanager.CarteHover += CardHover;
        eventmanager.CarteUnhover += CardUnover;

        _mouse.action.performed += UpdateMousPos;

        _click.action.started += Click;
        _click.action.canceled += UnClick;

    }
    private void OnDestroy()
    {
        eventmanager.CarteHover -= CardHover;
        eventmanager.CarteUnhover -= CardUnover;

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
        if (_DragCard != null)
        {
            _DragCard.transform.position = _mousePos;
        }
    }

    public void AddCard()
    {
        GameObject newobj = Instantiate(_data.GetCardPrefab());
        newobj.name = $"{ _index}";
        if (newobj.TryGetComponent<Carte>(out var compo))
        {
            _index++;
            Carte temp_c = NewCard(2);
            compo.name = temp_c.name;
            compo.type = temp_c.type;
            compo.text = temp_c.text;
            compo.action = temp_c.action;
        }
        if (_view != null) _view.CreateCard(newobj);
        AddInv(newobj);
    }

    private Carte NewCard(int id)
    {
        Carte carte = new Carte();

        carte.name = "fouting";
        carte.type = "action physique";
        carte.text = "le moment est venue de courir";
        carte.action = "run";

        return carte;
    }

    private void AddInv(GameObject obj)
    {
        Transform visu = _data.GetCardParentVisu().transform;
        GameObject parent = new GameObject("ParentInv_" + (_data.GetInvCarte().Count+1));

        parent.transform.SetParent(visu, false);
        obj.transform.SetParent(visu, false);

        Element_Inv element = new Element_Inv();
        element.obj = obj;
        element.parent = parent;

        _data.AddInv(element);



        int index = 1;
        int size = _data.GetInvCarte().Count;
        float ecart = 1f / (1 + size);
        SplineContainer spline = _data.GetCardParent();

        foreach (var e in _data.GetInvCarte())
        {
            float t = ecart * index;
            Vector3 posWorld = spline.transform.TransformPoint(spline.Spline.EvaluatePosition(t));

            e.parent.transform.SetParent(visu, false);
            e.parent.transform.position = posWorld;
            e.parent.transform.rotation = Quaternion.Euler(0,0, -(ecart * index - 0.5f) * _data.GetRotaInvMult());
            e.obj.GetComponent<Carte>().PositionMove(e.parent,true);

            index++;
        }

        
    }




    public void CardHover(GameObject card)
    {
        if(_draging) return;
        _hover = card;
        card.transform.SetParent(_data.GetHoverParent().transform);
    }
    public void CardUnover(GameObject card)
    {
        card.transform.SetParent(_data.GetParent(card).transform);
        if (_hover != card) return;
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
        _DragCard = _hover;
        _DragCard.transform.SetParent(_data.GetCardMove().transform);
        if (_DragCard.TryGetComponent<Carte>(out var c))
            c.Drag();

    }
    private void DropCard()
    {
        if(_DragCard == null) return;
        if (VerifDropPos())
        {

        }
        else
        {
            _draging = false;
            if (_DragCard.TryGetComponent<Carte>(out var c))
            {
                c.Drop(_data.GetParent(c.gameObject));
            }
            _DragCard = null;
        }
    }
    private bool VerifDropPos()
    {
        return false;
    }
        
}
