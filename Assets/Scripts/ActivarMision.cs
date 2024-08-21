using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivarMision : IMision
{
    public void StartMission()
    {
        Debug.Log("Comenzar");
    }

    public void CompleteMission()
    {
        Debug.Log("Lógica de la Misión");
    }
}
