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
    public TMP_Text _tmp_type;
    public TMP_Text _tmp_text;
    public TMP_Text _tmp_action;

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

    private GameObject _target_drop;


    private bool _select = false;
    private bool _move = false;

    private void Start()
    {
        _def_color = _bordur.color;
    }
    

    public void HoverEnter()
    {
        _bordur.color = _color_hover;
        _anima.Play("Hover");
        eventmanager.CarteHover?.Invoke(this.gameObject);
    }

    public void HoverExit()
    {
        if (_select) return;
        _bordur.color = _def_color;
        _anima.Play("Unhover");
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
    public void Drop(GameObject target)
    {
        _target_drop = target;
        _bordur.color = _color_hover;
        _select = false;
        PositionMove(target,true);
    }

    private void Update()
    {
        if (_select) RotaMove();

        if (_move) PositionMove();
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
    public void PositionMove(GameObject pos, bool rota)
    {
        _target_pos = pos.transform.position;
        if (rota) _rota_target = pos.transform.rotation;
        _move = true;
    }

    public void PositionMove()
    {
        transform.position = Vector3.Lerp(transform.position, _target_pos, Time.deltaTime * _move_speed);
        transform.rotation = Quaternion.Lerp(transform.rotation, _rota_target, Time.deltaTime * _rota_speed);
        if (Vector3.Distance(transform.position, _target_pos) < 0.1)
        {
            if (_target_drop != null) this.transform.SetParent(_target_drop.transform);
            _target_drop = null;
            _move = false;
        }
    }
}
