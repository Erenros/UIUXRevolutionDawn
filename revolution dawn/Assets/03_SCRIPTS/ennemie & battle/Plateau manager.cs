using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlateauManager : MonoBehaviour
{
    [SerializeField] private List<Area> _areas_ligene1_e;
    [SerializeField] private List<Area> _areas_ligene2_e;
    [SerializeField] private List<Area> _areas_ligene3_e;

    [SerializeField] private List<Area> _areas_ligene1_p;
    [SerializeField] private List<Area> _areas_ligene2_p;
    [SerializeField] private List<Area> _areas_ligene3_p;

    private List<List<Area>> _plateau_j = new();
    private List<List<Area>> _plateau_e = new();

    private void Start()
    {
        _plateau_e = new() { _areas_ligene1_e, _areas_ligene2_e, _areas_ligene3_e };
        _plateau_j = new() { _areas_ligene1_p, _areas_ligene2_p, _areas_ligene3_p };
    }
    public Area GetCardInJ(int l, int c)
    {
        return _plateau_j[l][c];
    }

    public Area GetCardInE(int l, int c)
    {
        return _plateau_e[l][c];
    }

    public bool GetFirstE(int l,out Carte carte)
    {
        foreach (var c in _plateau_e[l])
        {
            if (c.GetCardInZone(out var carte_return))
            {
                carte = carte_return;
                return true;
            }
        }
        carte = null;
        return false;
    }
    public bool GetFirstJ(int l, out Carte carte)
    {
        foreach (var c in _plateau_j[l])
        {
            if (c.GetCardInZone(out var carte_return))
            {
                carte = carte_return;
                return true;
            }
        }
        carte = null;
        return false;
    }
    public bool GetFirstE(int l, out Carte carte, out Area area)
    {
        foreach (var area_check in _plateau_e[l])
        {
            if (area_check.GetCardInZone(out var carte_return))
            {
                carte = carte_return;
                area = area_check;
                return true;
            }
        }
        area = null;
        carte = null;
        return false;
    }
    public bool GetFirstJ(int l, out Carte carte, out Area area)
    {
        foreach (var area_check in _plateau_j[l])
        {
            if (area_check.GetCardInZone(out var carte_return))
            {
                carte = carte_return;
                area = area_check;
                return true;
            }
        }
        area = null;
        carte = null;
        return false;
    }

    public void ApplieEffectInE(int l,int c)
    {
        // a faire 
    }
    public void ApplieEffectInJ(int l, int c)
    {
        // a faire
    }
    public List<Area> GetLineE(int l)
    {
        return _plateau_e[l];
    }
    public List<Area> GetLineJ(int l)
    {
        return _plateau_j[l];
    }
    public bool PlateauFullE()
    {
        foreach(var ligne  in _plateau_e)
        {
            foreach (var area in ligne)
            {
                if (area.GetFree()) return false;
            }
        }
        return true;
    }

    public bool GetRandomArea(TypePos type_pos, out Area a)
    {
        
        for (int try_find = 0; try_find < 10; try_find++)
        {
            List<Area> l_temp = _plateau_e[Random.Range(0, _plateau_e.Count)];
            a = l_temp[Random.Range(0, l_temp.Count)];
            if (a.GetFree()) return true;
        }
        a = null;
        return false;
    }
}
