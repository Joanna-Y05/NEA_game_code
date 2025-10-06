using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using GameUtils.Systems.DateTime;

public class saveData : MonoBehaviour
{
    // public static int instance = 0;

    public GameObject player;

    public string playerNameS;
    public float MagicAmtS;
    public float StrengthAmtS;
    public float DefenceAmtS;
    public int ExperiencePointsS;
    public int LevelS;
    public int CurrencyAmtS;
    public float healthAmtS;
    public float healthTotalS;
    public float MPTotalS;
    public float mpAmtS;
    public float damageS;
    public int weaponS;
    public float magicdamageS;
    public int EnemiesInGameS;
    public bool FluteS;
    public bool BrassFluteS;
    public float increaseS;
    public float questProgressS;
    public int[] objectTypeS;
    public Vector3 PositionS;

    //for time system
    public int hourS;
    public int dateInMonthS;
    public int seasonS;
    public int yearS;
    public int minutesS;

    public int appleS;
    public int fluteS;
    public int yellowberryS;
    public int blueberryS;
    public int purpleberryS;
    public int yellowslimeS;
    public int purpleslimeS;
    public int redslimeS;
    public int blueslimeS;
    public int healthtonicS;
    public int megahealthtonicS;
    public int ultimatehealthtonicS;
    public int mptonicS;
    public int megamptonicS;
    public int alltonicS;
    public int lifetonicS;
    public int windcubeS;
    public int eggsS;
    public int friedeggsS;
    public int ogredustS;
    public int meatS;
    public int gemS;
    public int manuscriptS;
    public int breadS;
    public int coinS;
    public int flower1S;
    public int flower2S;
    public int flower3S;

    public static bool saving = false;
    public static bool loading = false;
    private bool checkForload = false;
    private GameObject inventoryObj;

   /* private void Awake()
    {
        instance++;
    }*/
    // Start is called before the first frame update
    void Start()
    {
        /* if(instance > 1)
         {
             Destroy(gameObject);
         }
         else
         {
             DontDestroyOnLoad(this); //this ensures the game object is not deleted in the heirarchy
         }*/
        DontDestroyOnLoad(this);

        if (loading == true) //if the player has pressed to load the game
        {
            //this is to read the data within a file location where the save data is stored
            string fileLocation = Application.persistentDataPath + "/save.dat";
            StreamReader reader = new StreamReader(fileLocation);
            string saveData = reader.ReadToEnd();
            reader.Close();
            JsonUtility.FromJsonOverwrite(saveData, this); //overwrites this script with the data

            PlayerData.playerName = playerNameS; 
            loading = false; //turns loading to be false
            checkForload = true; //it then checks if there is load data

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (saving == true) //if the player is saving
        {
            saving = false;
            if (inventoryObj == null)
            {
                inventoryObj = GameObject.Find("MainCanvas"); //finds the main canvas which has the inventory script on it
            }
            //SAVE SYSTEM variables
            //this sets the variables to be the same as the data in the game
            playerNameS = PlayerData.playerName;
            MagicAmtS = PlayerData.MagicAmt;
            StrengthAmtS = PlayerData.StrengthAmt;
            DefenceAmtS = PlayerData.DefenceAmt;
            ExperiencePointsS = PlayerData.ExperiencePoints;
            LevelS = PlayerData.Level;
            CurrencyAmtS = PlayerData.CurrencyAmt;
            healthAmtS = PlayerData.healthAmt;
            healthTotalS = PlayerData.healthTotal;
            MPTotalS = PlayerData.MPTotal;
            mpAmtS = PlayerData.mpAmt;
            damageS = PlayerData.damage;
            weaponS = PlayerData.weapon;
            magicdamageS = PlayerData.magicdamage;
            EnemiesInGameS = PlayerData.EnemiesInGame;
            FluteS = WeaponInteractables.flute;
            BrassFluteS = WeaponInteractables.brassflute;
            increaseS = PlayerData.increase;
            questProgressS = PlayerData.questProgress;
            PositionS = PlayerData.Position;

            //time system save

            //savingTime();
            hourS = GameUtils.Systems.DateTime.TimeManager.hour2;
            dateInMonthS = GameUtils.Systems.DateTime.TimeManager.dateInMonth2;
            seasonS = GameUtils.Systems.DateTime.TimeManager.season2;
            minutesS = GameUtils.Systems.DateTime.TimeManager.minutes2;
            yearS = GameUtils.Systems.DateTime.TimeManager.year2;

            appleS = inventoryMenu.apple;
            fluteS = inventoryMenu.flute;
            yellowberryS = inventoryMenu.yellowberry;
            blueberryS = inventoryMenu.blueberry;
            purpleberryS = inventoryMenu.purpleberry;
            yellowslimeS = inventoryMenu.yellowslime;
            purpleslimeS = inventoryMenu.purpleslime;
            redslimeS = inventoryMenu.redslime;
            blueslimeS = inventoryMenu.blueslime;
            healthtonicS = inventoryMenu.healthtonic;
            megahealthtonicS = inventoryMenu.megahealthtonic;
            ultimatehealthtonicS = inventoryMenu.ultimatehealthtonic;
            mptonicS = inventoryMenu.mptonic;
            megamptonicS = inventoryMenu.megamptonic;
            alltonicS = inventoryMenu.alltonic;
            lifetonicS = inventoryMenu.lifetonic;
            windcubeS = inventoryMenu.windcube;
            eggsS = inventoryMenu.eggs;
            friedeggsS = inventoryMenu.friedeggs;
            ogredustS = inventoryMenu.ogredust;
            meatS = inventoryMenu.meat;
            gemS = inventoryMenu.gem;
            manuscriptS = inventoryMenu.manuscript;
            breadS = inventoryMenu.bread;
            coinS = inventoryMenu.coin;
            flower1S = inventoryMenu.flower1;
            flower2S = inventoryMenu.flower2;
            flower3S = inventoryMenu.flower3;

            for (int i = 0; i < 42; i++) //stores the inventory object types in an array in the save file
            {
                objectTypeS[i] = inventoryObj.GetComponent<inventoryMenu>().empty_slots[i].gameObject.GetComponent<HintShower>().objectType;
            }
            //this is responsible for now writing the JSON file with the save data
            string saveData = JsonUtility.ToJson(this);
            string fileLocation = Application.persistentDataPath + "/save.dat";
            StreamWriter writer = new StreamWriter(fileLocation);
            writer.WriteLine(saveData);
            writer.Close();

        }

        if(checkForload == true) //this then loads the data if there is a load
        {
            int sceneNumber = SceneManager.GetActiveScene().buildIndex;
            if(sceneNumber == 3 || sceneNumber ==4)
            {
                if(inventoryObj == null)
                {
                    inventoryObj = GameObject.Find("MainCanvas");
                }
                if(inventoryObj != null)
                {//this sets the in-game variables to be equal to the save data ones
                    PlayerData.playerName = playerNameS;
                    PlayerData.MagicAmt = MagicAmtS;
                    PlayerData.StrengthAmt = StrengthAmtS;
                    PlayerData.DefenceAmt = DefenceAmtS;
                    PlayerData.ExperiencePoints = ExperiencePointsS;
                    PlayerData.Level = LevelS;
                    PlayerData.CurrencyAmt = CurrencyAmtS;
                    PlayerData.healthAmt = healthAmtS;
                    PlayerData.healthTotal = healthTotalS;
                    PlayerData.MPTotal = MPTotalS;
                    PlayerData.mpAmt = mpAmtS;
                    PlayerData.damage = damageS;
                    PlayerData.weapon = weaponS;
                    PlayerData.magicdamage = magicdamageS;
                    PlayerData.EnemiesInGame = EnemiesInGameS;
                    WeaponInteractables.flute = FluteS;
                    WeaponInteractables.brassflute = BrassFluteS;
                    PlayerData.increase = increaseS;
                    PlayerData.questProgress = questProgressS;
                    PlayerData.Position = PositionS;

                    player = GameObject.FindGameObjectWithTag("Player");
                    player.transform.position = new Vector3(PositionS.x, PositionS.y, PositionS.z);

                    //loading time system
                    GameUtils.Systems.DateTime.TimeManager.hour2 = hourS;
                    GameUtils.Systems.DateTime.TimeManager.dateInMonth2 = dateInMonthS;
                    GameUtils.Systems.DateTime.TimeManager.season2  = seasonS;
                    GameUtils.Systems.DateTime.TimeManager.minutes2 = minutesS;
                    GameUtils.Systems.DateTime.TimeManager.year2 = yearS;

                    inventoryMenu.apple = appleS;
                    inventoryMenu.flute = fluteS;
                    inventoryMenu.yellowberry = yellowberryS;
                    inventoryMenu.blueberry = blueberryS;
                    inventoryMenu.purpleberry = purpleberryS;
                    inventoryMenu.yellowslime = yellowslimeS;
                    inventoryMenu.purpleslime = purpleslimeS;
                    inventoryMenu.redslime = redslimeS;
                    inventoryMenu.blueslime = blueslimeS;
                    inventoryMenu.healthtonic = healthtonicS;
                    inventoryMenu.megahealthtonic = megahealthtonicS;
                    inventoryMenu.ultimatehealthtonic = ultimatehealthtonicS;
                    inventoryMenu.mptonic = mptonicS;
                    inventoryMenu.megamptonic = megamptonicS;
                    inventoryMenu.alltonic = alltonicS;
                    inventoryMenu.lifetonic = lifetonicS;
                    inventoryMenu.windcube = windcubeS;
                    inventoryMenu.eggs = eggsS;
                    inventoryMenu.friedeggs = friedeggsS;
                    inventoryMenu.ogredust = ogredustS;
                    inventoryMenu.meat = meatS;
                    inventoryMenu.gem = gemS;
                    inventoryMenu.manuscript = manuscriptS;
                    inventoryMenu.bread = breadS;
                    inventoryMenu.coin = coinS;
                    inventoryMenu.flower1 = flower1S;
                    inventoryMenu.flower2 = flower2S;
                    inventoryMenu.flower3 = flower3S;

                    for (int i = 0; i < 42; i++)
                    {//this reconfigures the inventory with all the items it had during the save
                        inventoryObj.GetComponent<inventoryMenu>().empty_slots[i].sprite = inventoryObj.GetComponent<inventoryMenu>().Icons[objectTypeS[i]];
                        inventoryObj.GetComponent<inventoryMenu>().empty_slots[i].gameObject.GetComponent<HintShower>().objectType = objectTypeS[i];
                    }

                    checkForload = false;
                }
            }
        }
    }

    void savingTime(DateTime dateTime)
    {
        hourS = dateTime.hour;
    }

}

