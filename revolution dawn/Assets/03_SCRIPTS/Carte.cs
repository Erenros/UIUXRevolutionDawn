using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Carte : MonoBehaviour
{
    public string name;
    public string type;
    public string text;
    public string action;

    public TMP_Text _tmp_name;
    public TMP_Text _tmp_life;
    public TMP_Text _tmp_attaque;
    public TMP_Text _tmp_mana;

    [SerializeField] private Image _bordur;

    [SerializeField] private Color _color_hover;
    [SerializeField] private Color _color_select;


    [SerializeField] float _multi_mouve_x;
    [SerializeField] float _multi_mouve_y;
    [SerializeField] private float _rota_speed = 10f;
    [SerializeField] private float _move_speed = 10f;

    [SerializeField] private Animator _anima;


    private Color _def_color;

    private Vector3 _target_rotation;
    private Vector3 _target_pos;
    private Quaternion _rota_target;

    private Vector2 _last_pos;



    private bool _select = false;
    private bool _move = false;
    private bool _rota = false;

    private void Start()
    {
        _def_color = _bordur.color;
    }
    

    public void HoverEnter()
    {
        _bordur.color = _color_hover;
        _anima.Play("hover");
        eventmanager.CarteHover?.Invoke(this.gameObject);
    }

    public void HoverExit()
    {
        if (_select) return;
        _bordur.color = _def_color;
        _anima.Play("unhover");
        eventmanager.CarteUnhover?.Invoke(this.gameObject);
    }

    public void Select()
    {

    }

    public void Drag()
    {
        _bordur.color = _color_select;
        _select = true;
        _last_pos = transform.position;
    }
    public void Drop(Vector3 new_pos,Quaternion new_rota)
    {
        _bordur.color = _color_hover;
        _select = false;
        SetPosition(new_pos);
        SetRotation(new_rota);
    }
    public void Drop()
    {
        _bordur.color = _color_hover;
        _select = false;
        _move = true;
        _rota = true;
    }

    private void Update()
    {
        if (_select) RotaMove();

        if (_move) PositionMove();
        if (_rota) RotationMove();
    }

    private void RotaMove()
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
            _move = false;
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

    }
    public void SetRotation(Quaternion rota)
    {
        _rota_target = rota;
    }
}
