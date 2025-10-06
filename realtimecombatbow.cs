using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class realtimecombatbow : MonoBehaviour
{
    public GameObject enemy = null; //sets the ememy and enemy data to be empty
    public EnemyData enemyData = null;

    public GameObject placeholderEnemy;

    void Update()
    {
        if (enemy == null) //finds an object with the tag 'current enemy' and sets the             
        {
            //enemy variable to be equal to the gameobject with that tag
            //while also setting the enemy data to be equal to the enemydata component of that tagged enemy
            if(GameObject.FindGameObjectWithTag("CurrentEnemy") == null)
            {
                placeholderEnemy = GameObject.FindWithTag("placeholder");
                enemy = placeholderEnemy;
                enemyData = enemy.GetComponent<EnemyData>();
            }
            else
            {
                enemy = GameObject.FindWithTag("CurrentEnemy");
                enemyData = enemy.GetComponent<EnemyData>();
            }
           
        }
    }

    void OnTriggerEnter(Collider collider) //function for collisions with the collider on the object
    {

        if (collider.CompareTag("CurrentEnemy")) //checks if the enemy is hit is the current enemy
        {
            if (bowscript.fired == true) //if the fired boolean is true and it has hit the enemy, the enemies health

            {
                //decreases by the players calculated damage
                enemyData.Health -= PlayerData.damage;
                Debug.Log(PlayerData.damage + "damage done"); //the damage value is then written in the console
            }

        }

    }



}
