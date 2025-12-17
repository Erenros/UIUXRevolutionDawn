using System.Collections.Generic;
using UnityEngine;

public class View : MonoBehaviour
{
    [SerializeField] private Color _color;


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

}
