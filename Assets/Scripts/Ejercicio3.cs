using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Ejercicio3 : MonoBehaviour
{
    private void Start()
    {
        // Ejemplo de cómo usar las habilidades
        Skill skill = new PhysicalAttack();
        UseSkill(skill);

        skill = new MagicAttack();
        UseSkill(skill);

        skill = new Defense();
        UseSkill(skill);
    }

    private void Update()
    {

    }

    // Método que utiliza una habilidad dada
    public void UseSkill(Skill skill)
    {
        skill.Execute();
    }
}

//Estoy aplicando el polimorfismo por switch para lograr la refactorización
