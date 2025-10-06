using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactables : MonoBehaviour
{
    public int number;
    public bool apple = false;
    public bool flute = false;
    public bool yellowberry = false;
    public bool blueberry = false;
    public bool purpleberry = false;
    public bool yellowslime = false;
    public bool purpleslime = false;
    public bool redslime = false;
    public bool blueslime = false;
    public bool healthtonic = false;
    public bool megahealthtonic = false;
    public bool ultimatehealthtonic = false;
    public bool mptonic = false;
    public bool megamptonic = false;
    public bool alltonic = false;
    public bool lifetonic = false;
    public bool windcube = false;
    public bool eggs = false;
    public bool friedeggs = false;
    public bool ogredust = false;
    public bool meat = false;
    public bool gem = false;
    public bool manuscript = false;
    public bool bread = false;
    public bool coin = false;
    public bool flower1 = false;
    public bool flower2 = false;
    public bool flower3 = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (apple == true)
            {
                if (inventoryMenu.apple == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.apple++;
                Destroy(gameObject);
            }
            else if (flute == true)
            {
      
                    DisplayIcons();
                
                inventoryMenu.flute++;
                Destroy(gameObject);
            }
            else if (yellowberry == true)
            {
                if (inventoryMenu.yellowberry == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.yellowberry++;
                Destroy(gameObject);
            }
            else if (blueberry == true)
            {
                if (inventoryMenu.blueberry == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.blueberry++;
                Destroy(gameObject);
            }
            else if (purpleberry == true)
            {
                if (inventoryMenu.purpleberry == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.purpleberry++;
                Destroy(gameObject);
            }
            else if (yellowslime == true)
            {
                if (inventoryMenu.yellowslime == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.yellowslime++;
                Destroy(gameObject);
            }
            else if (purpleslime == true)
            {
                if (inventoryMenu.purpleslime == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.purpleslime++;
                Destroy(gameObject);
            }
            else if (redslime == true)
            {
                if (inventoryMenu.redslime == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.redslime++;
                Destroy(gameObject);
            }
            else if (blueslime == true)
            {
                if (inventoryMenu.blueslime == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.blueslime++;
                Destroy(gameObject);
            }
            else if (healthtonic == true)
            {
                if (inventoryMenu.healthtonic == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.healthtonic++;
                Destroy(gameObject);
            }
            else if (megahealthtonic == true)
            {
                if (inventoryMenu.megahealthtonic == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.megahealthtonic++;
                Destroy(gameObject);
            }
            else if (ultimatehealthtonic == true)
            {
                if (inventoryMenu.ultimatehealthtonic == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.ultimatehealthtonic++;
                Destroy(gameObject);
            }
            else if (mptonic == true)
            {
                if (inventoryMenu.mptonic == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.mptonic++;
                Destroy(gameObject);
            }
            else if (megamptonic == true)
            {
                if (inventoryMenu.megamptonic == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.megamptonic++;
                Destroy(gameObject);
            }
            else if (alltonic == true)
            {
                if (inventoryMenu.alltonic == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.alltonic++;
                Destroy(gameObject);
            }
            else if (lifetonic == true)
            {
                if (inventoryMenu.lifetonic == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.lifetonic++;
                Destroy(gameObject);
            }
            else if (windcube == true)
            { //because i want each one to be counted as a seperate item in inventory
                
                DisplayIcons();
        
                inventoryMenu.windcube++;
                Destroy(gameObject);
            }
            else if (eggs == true)
            {
                if (inventoryMenu.eggs == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.eggs++;
                Destroy(gameObject);
            }
            else if (friedeggs == true)
            { // because this is a meal it cannot be stacked so each one is a different item in the inventory

                DisplayIcons();
                inventoryMenu.friedeggs++;
                Destroy(gameObject);
            }
            else if (ogredust == true)
            {
                if (inventoryMenu.ogredust== 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.ogredust++;
                Destroy(gameObject);
            }
            else if (meat == true)
            {
                if (inventoryMenu.meat == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.meat++;
                Destroy(gameObject);
            }
            else if (gem == true)
            {
                if (inventoryMenu.gem == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.gem++;
                Destroy(gameObject);
            }
            else if (manuscript == true)
            {
                if (inventoryMenu.manuscript == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.manuscript++;
                Destroy(gameObject);
            }
            else if (bread == true)
            {
                if (inventoryMenu.bread == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.bread++;
                Destroy(gameObject);
            }
            else if (coin == true)
            {
                if (inventoryMenu.coin == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.coin++;
                Destroy(gameObject);
            }
            else if (flower1 == true)
            {
                if (inventoryMenu.flower1 == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.flower1++;
                Destroy(gameObject);
            }
            else if (flower2 == true)
            {
                if (inventoryMenu.flower2 == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.flower2++;
                Destroy(gameObject);
            }
            else if (flower3 == true)
            {
                if (inventoryMenu.flower3 == 0)
                {
                    DisplayIcons();
                }
                inventoryMenu.flower3++;
                Destroy(gameObject);
            }
            else
            {
                DisplayIcons();
                Destroy(gameObject);
            }

        }
    }

     void DisplayIcons()
    {
        inventoryMenu.newIcon = number;
        inventoryMenu.iconUpdate = true;
    }
}
