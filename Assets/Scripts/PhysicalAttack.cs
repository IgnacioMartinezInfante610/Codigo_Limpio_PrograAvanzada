using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PhysicalAttack : Skill
{
    // Implementación específica para el ataque físico
    public override void Execute()
    {
        Debug.Log("Executing Physical Attack logic");
    }
}

public class MagicAttack : Skill
{
    // Implementación específica para el ataque mágico
    public override void Execute()
    {
        Debug.Log("Executing Magic Attack logic");
    }
}

public class Defense : Skill
{
    // Implementación específica para la defensa
    public override void Execute()
    {
        Debug.Log("Executing Defense logic");
    }
}
