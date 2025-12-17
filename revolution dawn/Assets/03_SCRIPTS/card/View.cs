using System.Collections.Generic;
using UnityEngine;

public class View : MonoBehaviour
{
    [SerializeField] private Color _color;


    public GameObject CreateCard(GameObject c)
    {
        if (c.TryGetComponent<Carte>(out var compo))
        {
            compo._tmp_name.text =$"{ compo._name}";
            compo._tmp_life.text = $"{compo._life}";
            compo._tmp_attaque.text = $"{compo._attaque}";
            compo._tmp_mana.text = $"{compo._mana}";

            return c;
        }
        else
        {
            Destroy(c);
            return null;
        }

    }

}
