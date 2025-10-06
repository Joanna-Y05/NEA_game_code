using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class EquipmentInventory : MonoBehaviour
{ //only for weapons so far
    public GameObject equipmentInventory;
    public Image Weapon_slot;
    public Sprite[] WeaponsIcon;
    public Sprite emptyIcon;

    public static int newIcon = 0;
    public static bool iconUpdate = false;

    //description for weapon
    public int number;
    public Text itemName;
    public Text itemDescription;
    public Text StrAmt;
    public Text MagicAmt;
    public Text DefAmt;
    public Text CurrencyText;
    public Text Element;

    //weapon attachment gameobjects
    public GameObject fluteweapon;
    public GameObject brassfluteweapon;

    //weapon types:
    public bool flute = false;
    public bool brassflute = false;

    public GameObject flutebutton;
    public GameObject brassflutebutton;


    // Start is called before the first frame update
    void Start()
    {
        if(WeaponInteractables.flute == true)
        {
            flutebutton.SetActive(true);
        }
        if(WeaponInteractables.brassflute == true)
        {
            brassflutebutton.SetActive(true);
        }

       
            newIcon = PlayerData.weapon;
            iconUpdate = true;


    }
    void Update()
    {
        if (iconUpdate == true)
        {


            Weapon_slot.sprite = WeaponsIcon[newIcon];

            StartCoroutine(Reset());
        }

    }

    IEnumerator Reset()
    {
        yield return new WaitForSeconds(0.01f);
        iconUpdate = false;
    }

    public void SelectFlute()
    {
        number = 1;
        flute = true;
        brassflute = false;

        int fluteSTR = 100;
        int fluteDEF = 40;
        int fluteMAG = 200;
        string fluteElement = "Wind";
        itemName.text = "Flute of the HighWinds";
        itemDescription.text = "The flute that the rider of the high winds gave to you on the mountain peak, you remember her words, \'with great power comes great sacrifice\'";
        StrAmt.text = fluteSTR.ToString();
        DefAmt.text = fluteDEF.ToString();
        MagicAmt.text = fluteMAG.ToString();
        Element.text = fluteElement; // if errors this is a problem area

    }
    public void SelectBrassFlute()
    {
        number = 2;
        flute = false;
        brassflute = true;

        int fluteSTR = 20;
        int fluteDEF = 300;
        int fluteMAG = 100;
        string fluteElement = "none";
        itemName.text = "Brass Flute";
        itemDescription.text = "You found this flute while looking around granny's house, you were shocked to find that it transforms into a sword";
        StrAmt.text = fluteSTR.ToString();
        DefAmt.text = fluteDEF.ToString();
        MagicAmt.text = fluteMAG.ToString();
        Element.text = fluteElement;

    }

    public void Equip()
    {
        if (flute == true)
        {


            if (Weapon_slot.sprite == emptyIcon) //to equip it
            {
                PlayerData.weapon = 1;

                newIcon = number;
                iconUpdate = true;
                Debug.Log("you just equiped the flute");
                PlayerData.StrengthAmt += 100;
                PlayerData.DefenceAmt += 40;
                PlayerData.MagicAmt += 200;

               // fluteweapon.SetActive(true);


            }


            else if (Weapon_slot.sprite == WeaponsIcon[1]) // to unequip it
            {
                PlayerData.weapon = 0;

                newIcon = 0;
                iconUpdate = true;
                Debug.Log("you just unequiped the flute");
                PlayerData.StrengthAmt -= 100;
                PlayerData.DefenceAmt -= 40;
                PlayerData.MagicAmt -= 200;
                //fluteweapon.SetActive(false);

            }
        }
        if (brassflute == true)
        {


            if (Weapon_slot.sprite == emptyIcon) //to equip it
            {
                PlayerData.weapon = 2;

                newIcon = number;
                iconUpdate = true;
                Debug.Log("you just equiped the  brass flute");
                PlayerData.StrengthAmt += 20;
                PlayerData.DefenceAmt += 300;
                PlayerData.MagicAmt += 100;
               // brassfluteweapon.SetActive(true);

            }


            else if (Weapon_slot.sprite == WeaponsIcon[2]) // to unequip it
            {
                PlayerData.weapon = 0;

                newIcon = 0;
                iconUpdate = true;
                Debug.Log("you just unequiped the brass flute");
                PlayerData.StrengthAmt -= 20;
                PlayerData.DefenceAmt -= 300;
                PlayerData.MagicAmt -= 100;

                //brassfluteweapon.SetActive(false);

            }
        }

    }

}
