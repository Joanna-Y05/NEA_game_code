using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HintShower : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject HintBox;
    public Text message;

    public int objectType = 0;


    public void OnPointerEnter(PointerEventData eventData)
    {
        HintBox.SetActive(true);
        DisplayMessage();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HintBox.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        HintBox.SetActive(false);
    }


    void DisplayMessage()
    {
        if( objectType == 0)
        {
            message.text = "empty space within your satchel";
        }
        if (objectType == 1)
        {
            message.text = inventoryMenu.apple.ToString() +" of the reddest apples you have ever seen";
        }
        if (objectType == 2)
        {
            message.text = "The flute that the rider of the high winds gave to you on the mountain peak, you remember her words, 'with great power comes great sacrifice'";
        }
        if (objectType == 3)
        {
            message.text = inventoryMenu.yellowberry.ToString() + " yellow berries you picked near the trees of the highwind temple";
        }
        if (objectType == 4)
        {
            message.text = inventoryMenu.blueberry.ToString() + " blue berries you picked near the waters of the highwind temple, not to be confused with the blueberries which grow further north";
        }
        if (objectType == 5)
        {
            message.text = inventoryMenu.purpleberry.ToString() + " purple berries you bought from the village grocer, you remeber he said that these were the rarest berries in the highwinds";
        }
        if (objectType == 6)
        {
            message.text = inventoryMenu.yellowslime.ToString() + " of the yellow slime essence you collected from the slime monsters, you try to forget the gross collection method";
        }
        if (objectType == 7)
        {
            message.text = inventoryMenu.purpleslime.ToString() + " of the purple slime essence you collected from the slime monsters, you try to forget the gross collection method";
        }
        if (objectType == 8)
        {
            message.text = inventoryMenu.redslime.ToString() + " of the red slime essence you collected from the slime monsters, you try to forget the gross collection method";
        }
        if (objectType == 9)
        {
            message.text = inventoryMenu.blueslime.ToString() + " of the blue slime essence you collected from the slime monsters, you try to forget the gross collection method";
        }
        if (objectType == 10)
        {
            message.text = inventoryMenu.healthtonic.ToString() + " bottles of health tonics, the pharmacist says it will restore 50hp";
        }
        if (objectType == 11)
        {
            message.text = inventoryMenu.megahealthtonic.ToString() + " bottles of mega health tonics, the pharmacist says it will restore 200hp";
        }
        if (objectType == 12)
        {
            message.text = inventoryMenu.ultimatehealthtonic.ToString() + " bottles of ultimate health tonics, the pharamcist says it will restore 700hp";
        }
        if (objectType == 13)
        {
            message.text = inventoryMenu.mptonic.ToString() + " bottles of mp tonics, the mage says it will restore 20mp";
        }
        if (objectType == 14)
        {
            message.text = inventoryMenu.megamptonic.ToString() + " bottles of mega mp tonics, the mage says it will restore 100mp";
        }
        if (objectType == 15)
        {
            message.text = inventoryMenu.alltonic.ToString() + " bottles of mp & hp restoratives, the pharmacist says it will restore all mp and hp";
        }
        if (objectType == 16)
        {
            message.text = inventoryMenu.lifetonic.ToString() + " bottles of special kiss-of-life tonics, the mage says it will revive a fallen party member, surely there should be someside effects to that";
        }
        if (objectType == 17)
        {
            message.text = "a windcube from a trial within the highwinds temple";
        }
        if (objectType == 18)
        {
            message.text = inventoryMenu.eggs.ToString() + " eggs, great for cooking, hope the bird won't mind";
        }
        if (objectType == 19)
        {
            message.text = inventoryMenu.friedeggs.ToString() + " meal of fried eggs, cooked to perfection and the cook says it can even restore 20hp";
        }
        if (objectType == 20)
        {
            message.text = inventoryMenu.ogredust.ToString() + " heaps of ogre dust, wouldn't reccomend putting you nose too close to it";
        }
        if (objectType == 21)
        {
            message.text = inventoryMenu.meat.ToString() + " slices of meat, great for cooking or feeding the town's dogs";
        }
        if (objectType == 22)
        {
            message.text = inventoryMenu.gem.ToString() + " precious gems, these will sell for a lot but i may hold onto them to see if they will be useful in any crafting recipes";
        }
        if (objectType == 23)
        {
            message.text = inventoryMenu.manuscript.ToString() + " pieces of manuscript paper, great for writing songs and saving melodies i've thought of through the day";
        }
        if (objectType == 24)
        {
            message.text = inventoryMenu.bread.ToString() + " slices of bread, i don't know why i buy only slices and not loafs";
        }
        if (objectType == 25)
        {
            message.text = inventoryMenu.coin.ToString() + " gold coins, great fro buying stuff from shops and paying off stuborn lords";
        }
        if (objectType == 26)
        {
            message.text = inventoryMenu.flower1.ToString() + " of the reddest flowers you have ever seen";
        }
        if (objectType == 27)
        {
            message.text = inventoryMenu.flower2.ToString() + " of the most purple flowers you have ever seen";
        }
        if (objectType == 28)
        {
            message.text = inventoryMenu.flower3.ToString() + " of the most orangest flowers you have ever seen";
        }
      
    }
}
