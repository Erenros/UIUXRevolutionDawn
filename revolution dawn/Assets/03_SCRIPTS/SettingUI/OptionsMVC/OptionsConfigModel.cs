using System;

[Serializable]
public class OptionsConfigModel
{
    public bool soundEnabled = true;
    public float masterVolume = 1f;
    public float musicVolume = 1f;
    public float sfxVolume = 1f;
    public int skinIndex = 0;
    public int backgroundIndex = 0;
}