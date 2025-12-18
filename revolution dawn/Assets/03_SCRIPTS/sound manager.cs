using NUnit.Framework;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class soundmanager :MonoBehaviour
{
    [SerializeField] private List<sound> _audio_list;
    [SerializeField] private AudioSource _audio_source;

    public void PlaySound (string ame)
    {
        foreach (var e in _audio_list)
        {
            if (e.name == ame) _audio_source.PlayOneShot(e.audio);
        }
    }
    
}
