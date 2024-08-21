using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ejercicio5 : MonoBehaviour
{
    private void Start()
    {
        IMision mission = new ActivarMision();
        EmpezarMision(mission);
    }

    private void Update()
    {

    }

    public void EmpezarMision(IMision mission)
    {
        mission.StartMission();
    }
}

// se aplicaron los siguientes conceptos para la refactorización de este ejercicio: null object, eliminar herencia innecesaria, extraer clase y extraer interface
