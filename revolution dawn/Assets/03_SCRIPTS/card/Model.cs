using System.Collections.Generic;
using TMPro;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Splines;


public class Model : MonoBehaviour
{   
    [SerializeField] private int _life_p = 25;
    [SerializeField] private int _life_rest_p = 3;
    [SerializeField] private int _life_e = 25;
    [SerializeField] private int _life_rest_e = 3;
    [SerializeField] private int _mana = 2;
    [SerializeField] private int _hand_max = 5;
    [SerializeField] private int _number_start = 5;
    [SerializeField] private float _time_to_play = 10;
    [SerializeField] private float _rota_inv_multi = 100;
    [SerializeField] private List<Element_Inv> _card_in_inv = new();
    [SerializeField] private List<GameObject> _card_in_plat = new();
    [SerializeField] private GameObject _card_prefab;
    [SerializeField] private SplineContainer _card_parent;
    [SerializeField] private GameObject _card_parent_visu;
    [SerializeField] private GameObject _card_Moving;
    [SerializeField] private GameObject _hover_parent;
    [SerializeField] private CardManager _card_manager;
    [SerializeField] private PlateauManager _plateau_manager;
    [SerializeField] private TransPanel _transition;


    private int _mana_rest_p = 0;
    private int _mana_rest_e = 0;
    public TransPanel GetTrans() { return _transition;}
    public PlateauManager GetPlateauManager() { return _plateau_manager; }
    public CardManager GetCardManager() { return _card_manager; }
    public int GetCardNumberStart() { return _number_start; }
    public int GetLifeP() {  return _life_p; }
    public int GetLifeE() { return _life_p; }
    public int GetMana() { return _mana; }
    public void SetMana(int m) { _mana = m; }
    public int GetrestP() { return _mana_rest_p; }
    public void SetrestP(int m) { _mana_rest_p = m; }
    public int GetrestE() { return _mana_rest_e; }
    public void SetrestE(int m) { _mana_rest_e = m; }
    public int GetHandMax() { return _hand_max; }
    public float GetTimeToPlay() { return _time_to_play; }

    public float GetRotaInvMult() {  return _rota_inv_multi; }
    public List<Element_Inv> GetInvCarte() { return _card_in_inv; }

    public void AddLifeP(int life) { _life_rest_p += life; if (_life_rest_p > _life_p) _life_rest_p = _life_p; }
    public void AddLifeP() { _life_rest_p += 1; if (_life_rest_p > _life_p) _life_rest_p = _life_p; }
    public void RemoveLifeP(int life) { _life_rest_p -= life; if (_life_rest_p < 0) _life_rest_p = 0; }
    public void RemoveLifeP() { _life_rest_p -= 1; if (_life_rest_p < 0) _life_rest_p = 0; }
    public void SetLifeP(int life) { _life_rest_p = life; }

    public void AddLifeE(int life) { _life_rest_e += life; if (_life_rest_e > _life_e) _life_rest_e = _life_e; }
    public void AddLifeE() { _life_rest_e += 1; if (_life_rest_e > _life_e) _life_rest_e = _life_e; }
    public void RemoveLifeE(int life) { _life_rest_e -= life; if (_life_rest_e < 0) _life_rest_e = 0; }
    public void RemoveLifeE() { _life_rest_e -= 1; if (_life_rest_e < 0) _life_rest_e = 0; }
    public void SetLifeE(int life) { _life_rest_e = life; }

    public void SetLifeMaxP(int life) { _life_p = life; }
    public void SetLifeMaxE(int life) {_life_e = life; }

    public int GetLifeMaxP() { return _life_p; }
    public int GetLifeMaxE() { return _life_e; }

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
