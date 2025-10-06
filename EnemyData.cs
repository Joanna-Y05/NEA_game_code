using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyData : MonoBehaviour
{
    public bool boss;
    public float basehealth = 100; //the base health stat
    public float Health; // the current health stat
    public float strength = 100; //strength value
    public float defence = 10; // defence value
    public float magic = 10; //magic value

    public EnemyFollow followscript; //reference to followscript
    //which would be attached to the enemy

    public float damagebase = 10; //base damage
    public float damage; //damage value (this is the damage actually done)
    public float damagemax; // max damage value
    public float damagemin; // min damage value

    public float magicbase = 10; //base magic
    public float magicdamage; //magic damage value (this is the damage actually done)
    public float magicmax; //max magic value
    public float magicmin; // min magic value

    public bool isDead; //boolean for setting if the enemy is dead

    public int exp = 100; // exp earned from this battle

    public Text healthamt; //text component

    //public Text damageamt;
   // public GameObject damagepanel;

    void Start()
    {
        //damagepanel.SetActive(false);
        Health = basehealth; //sets the health to the base
        healthamt.text = Health.ToString(); //sets the health text component to the string value of health
        damage = 10; //resets the damage value
        magicdamage = 10; //resets the magic value
        isDead = false; //sets the enemy to be not dead


        followscript = GetComponent<EnemyFollow>(); //sets the followscript component to the follow script
        //component attached to the enemy.
       
    }

    void Update()
    {
        healthamt.text = Health.ToString();

        //section for calculating damage increase
        damagemax = damagebase * (10 * (strength / 100)) * 2;
        damagemin = 10;

        damage = Random.Range(damagemin, damagemax);//calculates a random value for the damage

        // section for calculating magic increase

        magicmax = magicbase * (10 * (magic / 100)) * 2;
        magicmin = 10;

        magicdamage = Random.Range(magicmin, magicmax);// calculates a random value for magic

        if(Health <= 0)
        {
                EnemyDeath(); //calls function Enemy Death when health reaches 0
            
            
        }


    }

    public void EnemyDeath()
    {

        if (followscript.TurnBased == true) //this is the branch for if it is turn based battle
        { 
            // will destroy enemy object from the turn based script
            isDead = true; 
            PlayerData.ExperiencePoints += exp;//adds the experience for this enemy to the exp in the player data script
            Debug.Log("enemy has died");
            PlayerData.EnemiesInGame--; //decreases the enemies in game variable in the player data script
        }
        else // this is the branch for if it is real-time combat
        {
            isDead = true;
            PlayerData.ExperiencePoints += exp;
            Debug.Log("enemy has died");
            Destroy(gameObject); //destroys enemy object in this script
            PlayerData.EnemiesInGame--;

        }
        
        
    }



}
