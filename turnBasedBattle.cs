using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;

public class turnBasedBattle : MonoBehaviour
{
    public GameObject Enemy; // enemy object in-game
    public EnemyData enemyData; //enemy data script reference
    public EnemyFollow enemyfollow; //enemy follow script reference 

    public Text playerhealth; //text component for the player HP

    public GameObject statUI; //reference to in-game stat UI
    public GameObject BattleUI; //reference to the battle UI 

    public string EnemyName;
    public string enemylvl;
    //for now i set these inside the inspector but in the future
    //i will be setting these from inside the enemy data script

    public int turn; //at the moment this is not in use because turns occur automatically
    //but in the future i want to have time wait before the enemy attacks

    public bool defence = false;
    public bool playerDefending = false;

    //text components for the enemy's stats
    public Text EnemyHealth;
    public Text EnemyBaseH;
    public Text EnemyLvl;
    public Text EnemyNameText;

    public int[] battleOrder = { 0, 1 }; //array for turns in the battle
    public Image dice1;
    public Image dice2;
    public Image dice3;
    public Sprite[] diceImages; //sprite array for the dice images

    public GameObject dice1object;
    public GameObject dice2object;
    public GameObject dice3object;

    public int dicevalue1; //these are for storing the values of the dice rolled
    public int dicevalue2;
    public int dicevalue3;

    public Animator dice1anim;
    public Animator dice2anim;
    public Animator dice3anim;

    public bool diceRolled = false;
    public bool turnplayed = false;

    public int attackstyle; //to set the enemy attack style

    public GameObject placeholderEnemy;

    public GameObject[] currentenemies;
    public int amtofenemies;

    // Start is called before the first frame update
    void Start()
    {
        turn = battleOrder[0]; //sets the turn to index 0 = enemy
        diceRolled = false;
        turnplayed = false;

        dice1object.SetActive(false); //sets all the dice objects to be inactive
        dice2object.SetActive(false);
        dice3object.SetActive(false);
        currentenemies = GameObject.FindGameObjectsWithTag("CurrentEnemy");
        amtofenemies = currentenemies.Length;
        Debug.Log("enemies in game: " + amtofenemies);
    }

    // Update is called once per frame
    void Update()
    {
        if(GameObject.FindGameObjectWithTag("CurrentEnemy") == null)
        {
            Enemy = placeholderEnemy;
            enemyData = Enemy.GetComponent<EnemyData>(); //gets the script components of that game object
            enemyfollow = Enemy.GetComponent<EnemyFollow>();
        }
        else
        {
            Enemy = GameObject.FindWithTag("CurrentEnemy"); //finds game object with the current enemy tag

            enemyData = Enemy.GetComponent<EnemyData>(); //gets the script components of that game object
            enemyfollow = Enemy.GetComponent<EnemyFollow>();
        }

        //this section sets all the text components to the values stored in the enemy data script
        EnemyBaseH.text = ((int)enemyData.basehealth).ToString();
        EnemyLvl.text = ("Lvl " + enemylvl);
        EnemyHealth.text = ((int)enemyData.Health).ToString();
        EnemyNameText.text = EnemyName;
        //this sets the text component for the player health
        playerhealth.text = PlayerData.healthAmt.ToString();

        if(enemyfollow.TurnBased == true) // this makes the battle UI active and in-game stats UI inactive
        {
            BattleUI.SetActive(true);
            statUI.SetActive(false);
            Time.timeScale = 0f; //sets there to be no time scale (pauses the game)
        }

        if (enemyData.isDead == true) //checks to see if enemy's health has reached 0
        {
            EndBattle(); //calls this function if true

        }
    }

    public void Attack() //for the attack button
    {
        EnemyAttack(); //allows the enemy to have their turn first

        RollDice(); //rolls the dice automatically
        if (defence == true)
        {
            Debug.Log("hit missed"); //if the enemy is defending on this turn, the hit misses
            defence = false; //resets the defence bool so the enemy is no longer defending
        }
        else //if the enemy is not defending this branch occurs
        {
            enemyData.Health -= PlayerData.damage * (dicevalue1 + dicevalue2 + dicevalue3); //new damage value based on dice
            Debug.Log("did " + (PlayerData.damage * (dicevalue1 + dicevalue2 + dicevalue3)) + "damage");
            Debug.Log("dice1 value = " + dicevalue1);
            Debug.Log("dice2 value = " + dicevalue2);
            Debug.Log("dice3 value = " + dicevalue3);
            //i used the console to tell me the output of the dice and the damage done to the enemy
        }

    }
    public void Magic()
    {// in future this will have different elemental choices under the button option
        EnemyAttack();

        RollDice();
        if (defence == true)
        {
            Debug.Log("hit missed");
            defence = false;
        }
        else
        {
            enemyData.Health -= PlayerData.magicdamage * (dicevalue1 + dicevalue2 + dicevalue3); //this attack uses the magic damage value instead
            Debug.Log("did " + (PlayerData.magicdamage * (dicevalue1 + dicevalue2 + dicevalue3)) + "damage");
            Debug.Log("dice1 value = " + dicevalue1);
            Debug.Log("dice2 value = " + dicevalue2);
            Debug.Log("dice3 value = " + dicevalue3);
        }
    }
    public void UseItem() // this will tie with the inventory to allow players to use potions
    {

    }
    public void Guard() //defence button in the command box
    {
        RollDice();
        //later on this will tie in with the players defence value and there will be a percentage calculated to see if the player
        //makes a successful attempt to guard or not

        playerDefending = true; //sets the bool player defence true so it can change the enemy attack behaviour
        Debug.Log("dice1 value = " + dicevalue1);
        Debug.Log("dice2 value = " + dicevalue2);
        Debug.Log("dice3 value = " + dicevalue3);
        EnemyAttack(); //enemy attacks after this is done because the attack needs to be against this defence command
    }
    public void Special()
    {
        //this will be implemented later on with specified weapon skills 
    }
    public void Run()
    {
        //this will be implemented later on just like with the guard function and will calculate if the player either
        //sucessfully escaped or not based on defence
    }

    public void RollDice() //function to calculate dice values
    {
        diceRolled = true; 

        dicevalue1 = Random.Range(1, 7); //calculates random value between 1 and 7 
        dice1.sprite = diceImages[dicevalue1]; //makes the sprite on the image = to the index of the number drawn

        dicevalue2 = Random.Range(1, 7);
        dice2.sprite = diceImages[dicevalue2];

        dicevalue3 = Random.Range(1, 7);
        dice3.sprite = diceImages[dicevalue3];

        dice1object.SetActive(true); //sets the dice game object active in-game
        dice2object.SetActive(true);
        dice3object.SetActive(true);

        StartCoroutine(Reset()); //this will make the game wait a few seconds to show the image and then disable it

    }

    IEnumerator Reset() //coroutine to reset the dice roll function
    {
        yield return new WaitForSeconds(2f); //waits for 2 seconds
        diceRolled = false; //sets dice rolled false

        dice1object.SetActive(false); //disables the game objects for the dice
        dice2object.SetActive(false);
        dice3object.SetActive(false);



    }

    public void EndBattle() //function to end the battle when enemy dies in turn-based combat
    {
        Debug.Log("battle ending");
        enemyData.Health = 0; //sets enemy health = 0 because value can below 0 and for aesthetic reasons i wanted to not show that
        Time.timeScale = 1f; //sets the time scale back to 1 = normal
        statUI.SetActive(true); //in-game UI set active
        BattleUI.SetActive(false); // battle UI set active
        enemyData.isDead = false; //stops an interation of exp to the character so it only occurs once
        enemyData.followscript.TurnBased = false;
        Destroy(Enemy); //destroys game object from this script
    }

    public void EnemyAttack() //function that implements enemy attacks on the player
    {
        attackstyle = Random.Range(1, 4); //picks a number between 1 and 4 (excluding 4)

        if (attackstyle == 1) // normal attack style
        {
            if(playerDefending == true)
            {
                Debug.Log("you were defending");
                PlayerData.healthAmt -= (enemyData.damage - (enemyData.damage * (PlayerData.DefenceAmt / 100))); //player takes less damage
                playerDefending = false;//sets the player defence status to be 'not defending'
            }
            else //if player not defending
            {
                Debug.Log("normal attack from enemy");
                PlayerData.healthAmt -= enemyData.damage; // health loss from player
            }

        }
        else if (attackstyle == 2) //magic attack style
        {
            if (playerDefending == true)
            {
                Debug.Log("you were defending");
                PlayerData.healthAmt -= (enemyData.magicdamage - (enemyData.magicdamage * (PlayerData.DefenceAmt / 100)));
                playerDefending = false;
            }
            else
            {
                Debug.Log("magic attack from enemy");
                PlayerData.healthAmt -= enemyData.magicdamage;
            }

        }
        else if (attackstyle == 3) //defending attack style
        {
            Debug.Log("enemy defended");
            defence = true; // hits will now miss when this is active
        }
    }

}
