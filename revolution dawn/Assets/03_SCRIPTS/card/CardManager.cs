using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    [SerializeField] private List<CardType> _all_card;

    public CardType GetRandomCard(int mana_dispo)
    {
        List<CardType> temp = new List<CardType>();
        foreach (CardType card in _all_card)
        {
            if (card.GetMana() < mana_dispo) temp.Add(card);
        }

        if (temp.Count > 0) 
        {
            return temp[Random.Range(0,temp.Count)];
        }
        return null;
    }
    public CardType GetRandomCard()
    {
        return _all_card[Random.Range(0, _all_card.Count)];
    }
}
