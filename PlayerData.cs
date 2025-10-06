using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using UnityEngine.SceneManagement;

public class PlayerData : MonoBehaviour
{
    public static string playerName = "Player";
    public static GameObject SpawnPoint;
    public static GameObject TheTarget;
    public static float MagicAmt = 1f;
    public static float StrengthAmt = 1f;
    public static float DefenceAmt = 1;
    public static int ExperiencePoints = 0;
    public static int Level = 1;
    public static int CurrencyAmt = 200;
    public static float healthAmt;
    public static float healthTotal = 100;
    public static float MPTotal = 20;
    public static float mpAmt;
    public static int EnemiesInGame;
    public static float questProgress = 0f;
    public static Vector3 Position;

    public float questProgressPublic;
    public int windcubeamt;
    public static float damage = 10;
    public float damagebase;
    public float damagemax;
    public float damagemin;
    public static int weapon = 0;

    public static float increase = 10;

    public static float magicdamage;
    public float magicmax;
    public float magicmin;
    public float magicbase = 10;

    public Text STRData;
    public Text DEFData;
    public Text MAGData;
    public Text Currency;
    public Text Name;

    //for battle system
    public Text LevelText;
    public Text EXP;




    // Start is called before the first frame update
    void Start()
    {

        mpAmt = MPTotal;
        healthAmt = healthTotal;
    }

    // Update is called once per frame
    void Update()
    {
        windcubeamt = inventoryMenu.windcube;
        questProgressPublic = questProgress;
        //to calculate player position
        Position = gameObject.transform.position;

        Currency.text = CurrencyAmt.ToString();
        STRData.text = StrengthAmt.ToString();
        DEFData.text = DefenceAmt.ToString();
        MAGData.text = MagicAmt.ToString();
        LevelText.text = Level.ToString();
        EXP.text = ExperiencePoints.ToString();
        Name.text = playerName;
        //section for calculating damage increase
        damagemax = damagebase * (increase * (StrengthAmt / 100)) * 2;
        damagemin = 10;

        damage = Random.Range(damagemin, damagemax);

        magicmax = magicbase * (increase * (MagicAmt / 100)) * 2;
        magicmin = 10;

        magicdamage = Random.Range(magicmin, magicmax);

        if (ExperiencePoints >= 100)
        {
            levelup();
        }

        if(healthAmt <= 0)
        {
            PlayerDeath();
        }

    }

    public void levelup()
    {
        Level++;
        Debug.Log("leveled up to level " + Level);
        ExperiencePoints -= 100;
        increase += 2;
        healthTotal += 10;
        healthAmt = healthTotal;
        MPTotal += 5;
        mpAmt = MPTotal;
    }

    public GameObject deathpanel;
    public GameObject BattleUI;

    public void PlayerDeath()
    {//function for player death
        BattleUI.SetActive(false);
        deathpanel.SetActive(true);
        Debug.Log("player died");
        Time.timeScale = 0f;
    }



}
