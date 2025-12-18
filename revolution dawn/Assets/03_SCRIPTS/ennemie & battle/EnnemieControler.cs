using UnityEngine;
using System.Collections.Generic;

public class EnnemieControler : MonoBehaviour
{
    [SerializeField] private Model _data;
    public void EnnemiePlay()
    {
        while (_data.GetPlateauManager().PlateauFullE())
        {

        }
    }
}
