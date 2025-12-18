using JetBrains.Annotations;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class View : MonoBehaviour
{
    [SerializeField] private Color _color;
    [SerializeField] private TMP_Text _card_number;

    [SerializeField] private TMP_Text _text_life_e;
    [SerializeField] private TMP_Text _text_mana_e;
    [SerializeField] private Image _bar_life_e;
    [SerializeField] private Image _bar_mana_e;


    [SerializeField] private TMP_Text _text_life_j;
    [SerializeField] private TMP_Text _text_mana_j;
    [SerializeField] private Image _bar_life_j;
    [SerializeField] private Image _bar_mana_j;


    [SerializeField] private TMP_Text _transition_text;
    [SerializeField] private Animator _transition_animator;



    public GameObject CreateCard(GameObject c)
    {
         
        if (c.TryGetComponent<Carte>(out var compo))
        {
            compo.SetPersso(compo.carde_type.GetPersso());
            compo.tmp_name.text =$"{ compo.carde_type.GetName()}";
            compo.tmp_life.text = $"{compo.carde_type.GetLife()}";
            compo.tmp_attaque.text = $"{compo.carde_type.GetAtt()}";
            compo.tmp_mana.text = $"{compo.carde_type.GetMana()}";
            
            return c;
        }
        else
        {
            Destroy(c);
            return null;
        }

    }
    public void UpdatCard(int n)
    {
        _card_number.text = $"{n}";
    }
    public void UpdateInfoE_life(float life, float life_m)
    {
        _text_life_e.text = $"{life}";
        _bar_life_e.fillAmount = life / life_m;
    }
    public void UpdateInfoE_mana(float mana, float mana_m)
    {
        _text_mana_e.text = $"{mana}";
        _bar_mana_e.fillAmount = mana / mana_m;
    }
    public void UpdateInfoJ_life(float life, float life_m)
    {
        _text_life_j.text = $"{life}";
        _bar_life_j.fillAmount = life / life_m;
    }
    public void UpdateInfoJ_mana(float mana, float mana_m)
    {
        _text_mana_j.text = $"{mana}";
        _bar_mana_j.fillAmount = (mana / mana_m);
    }

    public void Transition(string text)
    {
        _transition_text.text = text;
        _transition_animator.Play("spawn");
    }

}
