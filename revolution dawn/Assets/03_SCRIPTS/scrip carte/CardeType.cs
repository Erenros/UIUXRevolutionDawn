using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.LookDev;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewCard", menuName = "Cards/CardType")]
public class CardType : ScriptableObject
{
    [SerializeField] protected Sprite _persso;

    [SerializeField] protected string _name;
    [SerializeField] protected string _text;

    [SerializeField] protected int _life;
    [SerializeField] protected int _mana;
    [SerializeField] protected int _att;

    [SerializeField] protected TypePos _type;


    [SerializeField] public List<CardEffect> GetCardEffect;
    public Sprite GetPersso() { return _persso; }

    public string  GetName() { return _name; }
    public string GetText() { return _text; }

    public int GetLife() { return _life; }
    public int GetMana() { return _mana; }
    public int GetAtt() { return _att; }

    public TypePos GetTypePos() { return _type; }


}
