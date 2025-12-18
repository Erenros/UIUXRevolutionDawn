using UnityEngine;

public abstract class CardEffect : ScriptableObject
{
    public abstract void Apply(Carte source, Carte cible);
}
