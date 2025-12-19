using TMPro;
using UnityEngine;

public class TransPanel : MonoBehaviour
{
    [SerializeField] private Animator _anima;
    [SerializeField] private TMP_Text _text;

    public void PlayAnima(string animaText)
    {
        _text.text = animaText;
        _anima.Play("spawn");
    }
}
