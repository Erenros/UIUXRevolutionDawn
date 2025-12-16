using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.Splines;


public class Model : MonoBehaviour
{
    [SerializeField] private int _life= 3;
    [SerializeField] private int _money = 0;
    [SerializeField] private float _rota_inv_multi = 100;
    [SerializeField] private List<Element_Inv> _card_in_inv = new();
    [SerializeField] private List<GameObject> _card_in_plat = new();
    [SerializeField] private GameObject _card_prefab;
    [SerializeField] private SplineContainer _card_parent;
    [SerializeField] private GameObject _card_parent_visu;
    [SerializeField] private GameObject _card_Moving;
    [SerializeField] private GameObject _hover_parent;


    public int GetLife() {  return _life; }
    public int GetMoney() { return _money; }

    public float GetRotaInvMult() {  return _rota_inv_multi; }
    public List<Element_Inv> GetInvCarte() { return _card_in_inv; }

    public void AddLife(int life) { _life += life; }
    public void AddLife() { _life += 1; }
    public void RemoveLife(int life) { _life -= life; if (_life < 0) _life = 0; }
    public void RemoveLife() { _life -= 1; if (_life < 0) _life = 0; }
    public void SetLife(int life) { _life = life; }

    public void AddMoney(int money) { _money += money; }
    public void RemoveMoney(int money) { _money -= money; if (_money < 0) _money = 0; }
    public void SetMoney(int money) { _money = money; }

    public void AddInv(Element_Inv card) { _card_in_inv.Add(card);}
    public GameObject GetParent(GameObject card) 
    { 
        foreach(var e in _card_in_inv)
        {
            if (e.obj == card) return e.parent;
        }
        Debug.Log("erreur de retour");
        return null; 
    }
    public Element_Inv GetElement(GameObject card)
    {
        foreach (var e in _card_in_inv)
        {
            if (e.obj == card) return e;
        }
        Debug.Log("erreur de retour");
        Element_Inv erreur = new();
        return erreur;
    }
    public void RemoveInv(Element_Inv card) { _card_in_inv.Remove(card);}
    public void SetInv(List<Element_Inv> newInv) { _card_in_inv = newInv;}

    public void AddCardInPlat(GameObject card) { _card_in_plat.Add(card); }
    public void RemoveCardInPlat(GameObject card) { _card_in_plat.Remove(card); }

    public GameObject GetCardPrefab() { return _card_prefab; }
    public SplineContainer GetCardParent(){ return _card_parent; }
    public GameObject GetCardParentVisu() { return _card_parent_visu; }
    public GameObject GetCardMove() { return _card_Moving; }
    public GameObject GetHoverParent() { return _hover_parent; }


}
