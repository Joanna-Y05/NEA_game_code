using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using GameUtils.Systems.DateTime;

public class mainMenuScript : MonoBehaviour
{
    public GameObject mainmenu;
    public GameObject optionsmenu;
    public static bool newgame;

    public Button LoadButton; //reference to the loading button

    void Start()
    {
        if (Application.persistentDataPath + "/save.dat" == null)
        {
            //if there is no load data, the button is set to be not interactive
            LoadButton.interactable = false;
        }
        else
        {//if there is save data it is made interactive
            LoadButton.interactable = true;
        }
    }
    public void NewGame()
    {
        newgame = true;
        PlayerData.playerName = "player";
        PlayerData.MagicAmt = 1f;
        PlayerData.StrengthAmt = 1f;
        PlayerData.DefenceAmt = 1f;
        PlayerData.ExperiencePoints = 0;
        PlayerData.Level = 1;
        PlayerData.CurrencyAmt = 200;
        PlayerData.healthAmt = 100;
        PlayerData.healthTotal = 100;
        PlayerData.MPTotal = 20;
        PlayerData.mpAmt = 20;
        PlayerData.damage = 10;
        PlayerData.weapon = 0;
        PlayerData.magicdamage = 10;
        PlayerData.EnemiesInGame = 0;
        WeaponInteractables.flute = false;
        WeaponInteractables.brassflute = false;
        PlayerData.increase = 10;
        PlayerData.questProgress = 0;

        //restarting the time system
        TimeManager.hour2 = 6 ;
        TimeManager.dateInMonth2 = 1;
        TimeManager.season2 = 0;
        TimeManager.minutes2 = 0;
        TimeManager.year2 = 1;

        inventoryMenu.apple = 0;
        inventoryMenu.flute = 0;
        inventoryMenu.yellowberry = 0;
        inventoryMenu.blueberry = 0;
        inventoryMenu.purpleberry = 0;
        inventoryMenu.yellowslime = 0;
        inventoryMenu.purpleslime = 0;
        inventoryMenu.redslime = 0;
        inventoryMenu.blueslime = 0;
        inventoryMenu.healthtonic = 0;
        inventoryMenu.megahealthtonic = 0;
        inventoryMenu.ultimatehealthtonic = 0;
        inventoryMenu.mptonic = 0;
        inventoryMenu.megamptonic = 0;
        inventoryMenu.alltonic = 0;
        inventoryMenu.lifetonic = 0;
        inventoryMenu.windcube = 0;
        inventoryMenu.eggs = 0;
        inventoryMenu.friedeggs = 0;
        inventoryMenu.ogredust = 0;
        inventoryMenu.meat = 0;
        inventoryMenu.gem = 0;
        inventoryMenu.manuscript = 0;
        inventoryMenu.bread = 0;
        inventoryMenu.coin = 0;
        inventoryMenu.flower1 = 0;
        inventoryMenu.flower2 = 0;
        inventoryMenu.flower3 = 0;
        newgame = false;
        LevelLoader.sceneIndex = 2;
        SceneManager.LoadScene(1);
        
    }
    public void LoadGame()
    { //function to load the game

        saveData.loading = true; //sets the loading bool to be true
        LevelLoader.sceneIndex = 3;
        SceneManager.LoadScene(1);
        
        //loads the next scene (which is the load screen)
    }
    public void OptionsMenu()
    {
        mainmenu.SetActive(false);
        optionsmenu.SetActive(true);
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("quitting game test");
    }

    private void restartingTime(DateTime datetime)
    {
        datetime.hour = 6;
        datetime.day = Days.mon;
        datetime.date = 1;
        datetime.minutes = 0;
        datetime.season = Season.Spring;
    }
}
