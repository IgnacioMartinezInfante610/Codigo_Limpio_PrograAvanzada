using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ejercicio2 : MonoBehaviour
{
    public string personajeName;
    public int hp;
    public int attack;
    public int defense;
    public bool isDead;

    // Este método recibe un objeto de la clase 'CharacterInfo' y muestra su información.
    public void DisplayInfo(CharacterInfo info)
    {
        Debug.Log(info.GetName());
        Debug.Log(info.GetHealth());
        Debug.Log(info.GetAttack());
        Debug.Log(info.GetDefense());
    }

    public void Attack()
    {
        if (!isDead)
        {
            int damageDealt = attack - defense;
            if (damageDealt > 0)
            {
                hp -= damageDealt;
                if (hp <= 0)
                {
                    isDead = true;
                }
            }
        }
    }

    public void CastSpell()
    {
        if (!isDead)
        {
            int spellPower = 10;
            int spellDamage = spellPower - defense;
            if (spellDamage > 0)
            {
                hp -= spellDamage;
                if (hp <= 0)
                {
                    isDead = true;
                }
            }
        }
    }

    public void Heal()
    {
        if (!isDead)
        {
            hp += 15;
        }
    }
}

//Estoy utilizando objetos como parámetros para lograr la refactorización