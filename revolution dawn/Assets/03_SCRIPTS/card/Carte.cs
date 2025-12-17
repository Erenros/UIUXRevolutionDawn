using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Carte : MonoBehaviour
{
    [SerializeField] public CardType carde_type;

    public TMP_Text tmp_name;
    public TMP_Text tmp_life;
    public TMP_Text tmp_attaque;
    public TMP_Text tmp_mana;

    [SerializeField] private Image _persso;
    [SerializeField] private Image _bordur;

    [SerializeField] private Color _color_hover;
    [SerializeField] private Color _color_select;


    [SerializeField] float _multi_mouve_x;
    [SerializeField] float _multi_mouve_y;
    [SerializeField] private float _rota_speed;
    [SerializeField] private float _move_speed;

    [SerializeField] private Animator _anima;

    [SerializeField] private Capa _capa = Capa.None;

    [SerializeField] private TypePos _TypePos = TypePos.mid;


    private Color _def_color;

    private Vector3 _target_rotation;

    private Vector3 _target_pos;
    private Quaternion _rota_target;

    private Quaternion _memori_rota_target;

    private Vector2 _last_pos;

    private GameObject _parent;





    private bool _select;
    private bool _move;
    private bool _rota;
    private bool _lock = false;


    public Carte()
    {
        _select = false;
        _move = false;
        _rota = false;
    }
    private void Start()
    {
        _def_color = _bordur.color;
    }
    private void Update()
    {
        if (_select) RotaMoveMouse();

        if (_move) PositionMove();
        if (_rota) RotationMove();
    }
    public bool GetLock()
    {
        return _lock ;
    }
    public void HoverEnter()
    {
        if (!_lock) eventmanager.CarteHover?.Invoke(this);
        else HoverLock();
    }
    public void ReturnHoverEnter()
    {
        _bordur.color = _color_hover;
        _rota_target = Quaternion.Euler(0, 0, 0);
        _anima.Play("hover");
    }
    public void HoverLock()
    {
        // effect visu
    }
    public void HoverExit()
    {
        if (_select) return;
        if (!_lock) eventmanager.CarteUnhover?.Invoke(this);
        else UnhoverLock();

    }
    public void ReturnHoverExit()
    {
        _bordur.color = _def_color;
        _rota_target = _memori_rota_target;
        _anima.Play("unhover");

    }
    public void UnhoverLock()
    {
        // effect visuel 
    }
    public void Select()
    {

    }
    public void Drag()
    {
        
        _rota_target = Quaternion.Euler(0, 0, 0);
        _anima.Play("unhover");
        _bordur.color = _color_select;
        _select = true;
        _move = false;
        _rota = false;
        _last_pos = transform.position;
        DesactiveRay();
    }
    public void Drop()
    {
        _bordur.color = _def_color;
        _rota_target = _memori_rota_target;
        _select = false;
        _move = true;
        _rota = true;
        ActiveRay();
    }
    public void SetParent(GameObject parent)
    {
        _parent = parent;
        _target_pos = _parent.transform.position;
    }
    private void RotaMoveMouse()
    {
        Vector2 pos = transform.position;
        Vector2 diff = (_last_pos - pos);

        diff.x = diff.x * _multi_mouve_x;
        diff.y = diff.y * _multi_mouve_y;

        _last_pos = transform.position;

        _target_rotation = new Vector3(diff.y, 0, diff.x);

        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(_target_rotation), Time.deltaTime * _rota_speed);
    }
    public void PositionMove()
    {
        transform.position = Vector3.Lerp(transform.position, _target_pos, Time.deltaTime * _move_speed);
        if (Vector3.Distance(transform.position, _target_pos) < 0.1)
        {
            _move = false;
            if (_parent != null)
            {
                transform.SetParent(_parent.transform);
                _move = false;
            }

        }
    }
    public void RotationMove()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, _rota_target, Time.deltaTime * _rota_speed); 
        if (Quaternion.Dot(transform.rotation, _rota_target) < 0.1)
            _rota = false;
    }
    public void SetPosition(Vector3 pos)
    {
        _target_pos = pos;
        _move = true;

    }
    public void SetRotation(Quaternion rota)
    {
        _rota_target = rota;
        _memori_rota_target = rota;
        _rota = true;
    }
    public void MoveToParent(GameObject parent_moving)
    {
        SetParent(parent_moving);
        Drop();
    }
    public void ActiveRay()
    {
        _persso.raycastTarget = true;
    }
    public void DesactiveRay()
    {
        _persso.raycastTarget = false;
    }
    public TypePos GetTypePosCard()
    {
        return _TypePos;
    }
    public void HoverArea()
    {
        // effect visu
    }
    public void UnhoverArea()
    {
        // effect visu
    }


    public void Lock()
    {
        _lock = true;
    }

    public void SetPersso(Sprite p)
    {
        _persso.sprite = p;
    }
}
