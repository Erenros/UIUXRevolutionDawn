using System.Collections.Generic;
using UnityEngine;

public class View : MonoBehaviour
{
    [SerializeField] private Color _color;


    public GameObject CreateCard(GameObject c)
    {
        if (c.TryGetComponent<Carte>(out var compo))
        {
            compo.name = compo.name;
            compo.type = compo.type;
            compo.text = compo.text;
            compo.action = compo.action;

            compo._tmp_name.text = compo.name;
            compo._tmp_life.text = compo.type;
            compo._tmp_attaque.text = compo.text;
            compo._tmp_mana.text = compo.action;

            return c;
        }
        else
        {
            Destroy(c);
            return null;
        }

    }

}
