using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopScript : MonoBehaviour
{
    public GameObject shopUI;
    public Text itemName;
    public Text itemDescription;
    public Text itemAmount;
    public Text itemPrice;
    public Text CurrencyText;
    public int number;

    //actual items in shop
    public static int yellowberry = 10;
    public static int blueberry = 4;
    public static int purpleberry = 1;
    public static int healthtonic = 6;
    public static int megahealthtonic = 20;
    public static int ultimatehealthtonic = 5;
    public static int mptonic = 10;
    public static int megamptonic = 12;
    public static int alltonic = 5;
    public static int lifetonic = 2;
    public static int eggs = 6;
    public static int friedeggs = 7;
    public static int ogredust = 8;
    public static int meat = 2;
    public static int gem = 1;
    public static int manuscript = 10;
    public static int bread = 9;
    public static int flower1 = 10;
    public static int flower2 = 12;
    public static int flower3 = 15;

    public bool yellowberrySelected = false;
    public bool blueberrySelected = false;
    public bool purpleberrySelected = false;
    public bool healthtonicSelected = false;
    public bool megahealthtonicSelected = false;
    public bool ultimatehealthtonicSelected = false;
    public bool mptonicSelected = false;
    public bool megamptonicSelected = false;
    public bool alltonicSelected = false;
    public bool lifetonicSelected = false;
    public bool eggsSelected = false;
    public bool friedeggsSelected = false;
    public bool ogredustSelected = false;
    public bool meatSelected = false;
    public bool gemSelected = false;
    public bool manuscriptSelected = false;
    public bool breadSelected = false;
    public bool flower1Selected = false;
    public bool flower2Selected = false;
    public bool flower3Selected = false;

    // Start is called before the first frame update
    void Start()
    {
        yellowberry = 10;
        blueberry = 4;
        purpleberry = 1;
        healthtonic = 6;
        megahealthtonic = 20;
        ultimatehealthtonic = 5;
        mptonic = 10;
        megamptonic = 12;
        alltonic = 5;
        lifetonic = 2;
        eggs = 6;
        friedeggs = 7;
        ogredust = 8;
        meat = 2;
        gem = 1;
        manuscript = 10;
        bread = 9;
        flower1 = 10;
        flower2 = 12;
        flower3 = 15;

        CurrencyText.text = PlayerData.CurrencyAmt.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (shopUI.activeSelf == true)
        {
            Time.timeScale = 0f;
        }
    }
    public void SelectYellowBerry()
    {
        yellowberrySelected = true;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int yberryprice = 20;
        itemName.text = "golden yellow berries";
        itemDescription.text = "sweet yellow berries foraged from the mountains of the southern region, they taste sweeter on hot days";
        itemAmount.text = yellowberry.ToString();
        itemPrice.text = yberryprice.ToString();

    }
    public void SelectBlueberry()
    {
        yellowberrySelected = false;
        blueberrySelected = true;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int bberryprice = 30;
        itemName.text = "dark blue berries";
        itemDescription.text = "sour blue berries foraged from the coastal region of turtle bay, if they are so sour i really don't know why people buy them";
        itemAmount.text = blueberry.ToString();
        itemPrice.text = bberryprice.ToString();

    }
    public void Selectpurpleberry()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = true;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int pberryprice = 200;
        itemName.text = "excellent quality purple berries";
        itemDescription.text = "these berries are the rarest of their kind, harvested from the floating airship's garden in Giavegus, it is said that it is punishable by law to eat a handle before the princess there";
        itemAmount.text = purpleberry.ToString();
        itemPrice.text = pberryprice.ToString();

    }
    public void Selecthealthtonic()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = true;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int htprice = 50;
        itemName.text = "health tonic";
        itemDescription.text = "a flask of health tonic specially crafted by the town's mage, she says each one will restore 50hp";
        itemAmount.text = healthtonic.ToString();
        itemPrice.text = htprice.ToString();

    }
    public void SelectMegahealthtonic()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = true;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int mhtprice = 200;
        itemName.text = "mega health tonics";
        itemDescription.text = "a flask of mega health tonic specially crafted by the town's mage, she says each one will restore 200hp";
        itemAmount.text = megahealthtonic.ToString();
        itemPrice.text = mhtprice.ToString();

    }
    public void SelectUltimateHealthTonic()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = true;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int uhtprice = 700;
        itemName.text = "ultimate health tonic";
        itemDescription.text = "a flask of health tonic specially crafted by the town's mage, she says each one will restore 700hp";
        itemAmount.text = ultimatehealthtonic.ToString();
        itemPrice.text = uhtprice.ToString();

    }
    public void SelectMPTonic()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = true;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int mtprice = 30;
        itemName.text = "MP Tonic";
        itemDescription.text = "a flask of MP tonic specially crafted by the town's mage, she says each one will restore 20mp";
        itemAmount.text = mptonic.ToString();
        itemPrice.text = mtprice.ToString();

    }
    public void SelectMegaMPTonic()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = true;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int mmtprice = 200;
        itemName.text = "Mega MP tonic";
        itemDescription.text = "a flask of health tonic specially crafted by the town's mage, she says each one will restore 100mp";
        itemAmount.text = megamptonic.ToString();
        itemPrice.text = mmtprice.ToString();

    }
    public void SelectAllStatTonic()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = true;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int astprice = 1000;
        itemName.text = "mp & hp restorative";
        itemDescription.text = "a flask of mp & hp restorative specially crafted by the town's mage, she says each one will restore all hp and mp, you wonder what kind of side effects a potion this good could cause, when you asked her about it, she fell silent";
        itemAmount.text = alltonic.ToString();
        itemPrice.text = astprice.ToString();

    }
    public void SelectLifeTonic()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = true;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int lprice = 1000;
        itemName.text = "kiss-of-life";
        itemDescription.text = "a flask of a special tonic specially crafted by the town's mage that can bring a fallen party member back to life, let's hope we don't start a zombie apocalypse";
        itemAmount.text = lifetonic.ToString();
        itemPrice.text = lprice.ToString();

    }
    public void SelectEgg()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = true;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int eggprice = 40;
        itemName.text = "egg";
        itemDescription.text = "an egg layed by one of the town chickens";
        itemAmount.text = eggs.ToString();
        itemPrice.text = eggprice.ToString();

    }
    public void SelectFriedegg()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = true;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int friedeggprice = 60;
        itemName.text = "crispy fried eggs";
        itemDescription.text = "eggs fried in kicthens of the town's tavern, you ask how fresh the meal is and the shopkeeper just nods his head";
        itemAmount.text = friedeggs.ToString();
        itemPrice.text = friedeggprice.ToString();

    }
    public void SelectOgreDust()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = true;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int ODprice = 100;
        itemName.text = "Ogre Dust";
        itemDescription.text = "dust deprived from a fallen Ogre, don't breath too close it or you might inhale some particles, and let's just say you will wish you couldn't smell for weeks";
        itemAmount.text = ogredust.ToString();
        itemPrice.text = ODprice.ToString();

    }
    public void SelectMeat()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = true;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int meatprice = 70;
        itemName.text = "slab of meat";
        itemDescription.text = "Some red meat from a mystery animal, great for cooking with";
        itemAmount.text = meat.ToString();
        itemPrice.text = meatprice.ToString();

    }
    public void SelectGem()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = true;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int gemprice = 2000;
        itemName.text = "rare Blue Gem";
        itemDescription.text = "the shopkeeper says a lone adventurer traded this for his special eggs one morning saying he would return for it, but he never came back, finders keepers i guess";
        itemAmount.text = gem.ToString();
        itemPrice.text = gemprice.ToString();

    }
    public void SelectManuscript()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = true;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int manuscriptprice = 100;
        itemName.text = "music manuscript";
        itemDescription.text = "some ready to use sheets of music manuscript for when you want to jot those meolodies which are stuck in your head down";
        itemAmount.text = manuscript.ToString();
        itemPrice.text = manuscriptprice.ToString();

    }
    public void SelectBread()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = true;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = false;

        int breadprice = 40;
        itemName.text = "Sweet Honey Bread";
        itemDescription.text = "Bread baked by the town's very own baker - Palen, he delivers exactly 9 loaves every morning";
        itemAmount.text = bread.ToString();
        itemPrice.text = breadprice.ToString();

    }
    public void SelectFlower1()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = true;
        flower2Selected = false;
        flower3Selected = false;

        int flowerprice = 40;
        itemName.text = "red flower";
        itemDescription.text = "just some red flower";
        itemAmount.text = flower1.ToString();
        itemPrice.text = flowerprice.ToString();

    }

    public void SelectFlower2()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = true;
        flower3Selected = false;

        int flowerprice = 40;
        itemName.text = "purple flower";
        itemDescription.text = "just some purple flower";
        itemAmount.text = flower2.ToString();
        itemPrice.text = flowerprice.ToString();

    }
    public void SelectFlower3()
    {
        yellowberrySelected = false;
        blueberrySelected = false;
        purpleberrySelected = false;
        healthtonicSelected = false;
        megahealthtonicSelected = false;
        ultimatehealthtonicSelected = false;
        mptonicSelected = false;
        megamptonicSelected = false;
        alltonicSelected = false;
        lifetonicSelected = false;
        eggsSelected = false;
        friedeggsSelected = false;
        ogredustSelected = false;
        meatSelected = false;
        gemSelected = false;
        manuscriptSelected = false;
        breadSelected = false;
        flower1Selected = false;
        flower2Selected = false;
        flower3Selected = true;

        int flowerprice = 40;
        itemName.text = "orange flower";
        itemDescription.text = "just some orange flower";
        itemAmount.text = flower3.ToString();
        itemPrice.text = flowerprice.ToString();

    }

    public void Buy()
    {
        if (yellowberrySelected == true)
        {
            if (yellowberry != 0)
            {
                if (PlayerData.CurrencyAmt >= 20)
                {
                    if (inventoryMenu.yellowberry == 0)
                    {
                        number = 3;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.yellowberry++;

                    Debug.Log("you just bought yellow berries");
                    yellowberry = yellowberry - 1;
                    itemAmount.text = yellowberry.ToString();
                    PlayerData.CurrencyAmt -=  20; // if errors this is the problem area
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (blueberrySelected == true)
        {
            if (blueberry != 0)
            {
                if (PlayerData.CurrencyAmt >= 30)
                {
                    if (inventoryMenu.blueberry == 0)
                    {
                        number = 4;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.blueberry++;

                    Debug.Log("you just bought blue berries");
                    blueberry = blueberry - 1;
                    itemAmount.text = blueberry.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 30;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                   
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (purpleberrySelected == true)
        {
            if (purpleberry != 0)
            {
                if (PlayerData.CurrencyAmt >= 200)
                {
                    if (inventoryMenu.purpleberry == 0)
                    {
                        number = 5;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.purpleberry++;

                    Debug.Log("you just bought purple berries");
                    purpleberry = purpleberry - 1;
                    itemAmount.text = purpleberry.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 200;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (healthtonicSelected == true)
        {
            if (healthtonic != 0)
            {
                if (PlayerData.CurrencyAmt >= 50)
                {
                    if (inventoryMenu.healthtonic == 0)
                    {
                        number = 10;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.healthtonic++;

                    Debug.Log("you just bought a health tonic");
                    healthtonic = healthtonic - 1;
                    itemAmount.text = healthtonic.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 50;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                    
                }
                else
                {
                    Debug.Log("you don't have enough money");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (megahealthtonicSelected == true)
        {
            if (megahealthtonic != 0)
            {
                if (PlayerData.CurrencyAmt >= 200)
                {
                    if (inventoryMenu.megahealthtonic == 0)
                    {
                        number = 11;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }

                    inventoryMenu.megahealthtonic++;
                    Debug.Log("you just bought a mega health tonic");
                    megahealthtonic = megahealthtonic - 1;
                    itemAmount.text = megahealthtonic.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 200;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                   
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (ultimatehealthtonicSelected == true)
        {
            if (ultimatehealthtonic != 0)
            {
                if (PlayerData.CurrencyAmt >= 700)
                {
                    if (inventoryMenu.ultimatehealthtonic == 0)
                    {
                        number = 12;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.ultimatehealthtonic++;

                    Debug.Log("you just bought an ultimate health tonic");
                    ultimatehealthtonic = ultimatehealthtonic - 1;
                    itemAmount.text = ultimatehealthtonic.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 700;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (mptonicSelected == true)
        {
            if (mptonic != 0)
            {
                if (PlayerData.CurrencyAmt >= 30)
                {
                    if (inventoryMenu.mptonic == 0)
                    {
                        number = 13;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.mptonic++;

                    Debug.Log("you just bought an mp tonic");
                    mptonic = mptonic - 1;
                    itemAmount.text = mptonic.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 30;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                    
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (megamptonicSelected == true)
        {
            if (megamptonic != 0)
            {
                if (PlayerData.CurrencyAmt >= 200)
                {
                    if (inventoryMenu.megamptonic == 0)
                    {
                        number = 14;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.megamptonic++;

                    Debug.Log("you just bought a mega mp tonic");
                    megamptonic = megamptonic - 1;
                    itemAmount.text = megamptonic.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 200;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                    
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (alltonicSelected == true)
        {
            if (alltonic != 0)
            {
                if (PlayerData.CurrencyAmt >= 1000)
                {
                    if (inventoryMenu.alltonic == 0)
                    {
                        number = 15;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.alltonic++;

                    Debug.Log("you just bought a hp and mp restorative");
                    alltonic = alltonic - 1;
                    itemAmount.text = alltonic.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 1000;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                   
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (lifetonicSelected == true)
        {
            if (lifetonic != 0)
            {
                if (PlayerData.CurrencyAmt >= 1000)
                {
                    if (inventoryMenu.lifetonic == 0)
                    {
                        number = 16;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.lifetonic++;

                    Debug.Log("you just bought a kiss-of-life tonic");
                    lifetonic = lifetonic - 1;
                    itemAmount.text = lifetonic.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 1000;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                  
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (eggsSelected == true)
        {
            if (eggs != 0)
            {
                if (PlayerData.CurrencyAmt >= 40)
                {
                    if (inventoryMenu.eggs == 0)
                    {
                        number = 18;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.eggs++;

                    Debug.Log("you just bought an egg");
                    eggs = eggs - 1;
                    itemAmount.text = eggs.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 40;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                   
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (friedeggsSelected == true)
        {
            if (friedeggs != 0)
            {
                if (PlayerData.CurrencyAmt >= 60)
                {
                    if (inventoryMenu.friedeggs == 0)
                    {
                        number = 19;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.friedeggs++;

                    Debug.Log("you just bought a fried egg");
                    friedeggs = friedeggs - 1;
                    itemAmount.text = friedeggs.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 60;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                    
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (ogredustSelected == true)
        {
            if (ogredust != 0)
            {
                if (PlayerData.CurrencyAmt >= 100)
                {
                    if (inventoryMenu.ogredust == 0)
                    {
                        number = 20;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.ogredust++;

                    Debug.Log("you just bought ogre dust");
                    ogredust = ogredust - 1;
                    itemAmount.text = ogredust.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 100;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                   
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (meatSelected == true)
        {
            if (meat != 0)
            {
                if (PlayerData.CurrencyAmt >= 70)
                {
                    if (inventoryMenu.meat == 0)
                    {
                        number = 21;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.meat++;

                    Debug.Log("you just bought meat");
                    meat = meat - 1;
                    itemAmount.text = meat.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 70;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                  
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (gemSelected == true)
        {
            if (gem != 0)
            {
                if (PlayerData.CurrencyAmt >= 2000)
                {
                    if (inventoryMenu.gem == 0)
                    {
                        number = 22;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.gem++;

                    Debug.Log("you just bought a gem");
                    gem = gem - 1;
                    itemAmount.text = gem.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 2000;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                   
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (manuscriptSelected == true)
        {
            if (manuscript != 0)
            {
                if (PlayerData.CurrencyAmt >= 100)
                {
                    if (inventoryMenu.manuscript == 0)
                    {
                        number = 23;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.manuscript++;

                    Debug.Log("you just bought manuscript");
                    manuscript = manuscript - 1;
                    itemAmount.text = manuscript.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 100;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                   
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (breadSelected == true)
        {
            if (bread != 0)
            {
                if (PlayerData.CurrencyAmt >= 40)
                {
                    if (inventoryMenu.bread == 0)
                    {
                        number = 24;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.bread++;

                    Debug.Log("you just bought bread");
                    bread = bread - 1;
                    itemAmount.text = bread.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 40;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                   
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (flower1Selected == true)
        {
            if (flower1 != 0)
            {
                if (PlayerData.CurrencyAmt >= 40)
                {
                    if (inventoryMenu.flower1 == 0)
                    {
                        number = 26;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.flower1++;

                    Debug.Log("you just bought red flowers");
                    flower1 = flower1 - 1;
                    itemAmount.text = flower1.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 40;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                    
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (flower2Selected == true)
        {
            if (flower2 != 0)
            {
                if (PlayerData.CurrencyAmt >= 40)
                {
                    if (inventoryMenu.flower2 == 0)
                    {
                        number = 27;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.flower2++;
                    Debug.Log("you just bought purple flowers");
                    flower2 = flower2 - 1;
                    itemAmount.text = flower2.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 40;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
        else if (flower3Selected == true)
        {
            if (flower3 != 0)
            {
                if (PlayerData.CurrencyAmt >= 40)
                {
                    if (inventoryMenu.flower3 == 0)
                    {
                        number = 28;
                        inventoryMenu.newIcon = number;
                        inventoryMenu.iconUpdate = true;
                        //DisplayIcons();
                    }
                    inventoryMenu.flower3++;
                    Debug.Log("you just bought orange flowers");
                    flower3 = flower3 - 1;
                    itemAmount.text = flower3.ToString();
                    PlayerData.CurrencyAmt = PlayerData.CurrencyAmt - 40;
                    CurrencyText.text = PlayerData.CurrencyAmt.ToString();

                    
                }
                else
                {
                    Debug.Log("you broke");
                }
            }
            else
            {
                Debug.Log(" there's none left ");
            }
        }
    }

    public void Back()
    {
        shopUI.SetActive(false);
        Time.timeScale = 1f;
    }

   /* void DisplayIcons()
    {
        inventoryMenu.newIcon = number;
        inventoryMenu.iconUpdate = true;
    }*/
}
