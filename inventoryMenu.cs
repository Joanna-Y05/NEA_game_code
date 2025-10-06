using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class inventoryMenu : MonoBehaviour
{
    public GameObject InventoryMenu;
    public GameObject Pausemenu;
    public Image[] empty_slots;
    public Sprite[] Icons;
    public Sprite emptyIcon;

    public static int apple = 0;
    public static int flute = 0;
    public static int yellowberry = 0;
    public static int blueberry = 0;
    public static int purpleberry = 0;
    public static int yellowslime = 0;
    public static int purpleslime = 0;
    public static int redslime = 0;
    public static int blueslime = 0;
    public static int healthtonic = 0;
    public static int megahealthtonic = 0;
    public static int ultimatehealthtonic = 0;
    public static int mptonic = 0;
    public static int megamptonic = 0;
    public static int alltonic = 0;
    public static int lifetonic = 0;
    public static int windcube = 0;
    public static int eggs = 0;
    public static int friedeggs = 0;
    public static int ogredust = 0;
    public static int meat = 0;
    public static int gem = 0;
    public static int manuscript = 0;
    public static int bread = 0;
    public static int coin = 0;
    public static int flower1 = 0;
    public static int flower2 = 0;
    public static int flower3 = 0;

    public static int newIcon = 0;
    public static bool iconUpdate = false;
    private int max;

    void Start()
    {
        max = empty_slots.Length;

    }

    // Update is called once per frame
    void Update()
    {
        if (iconUpdate == true)
        {
            for (int i = 0; i < max; i++)
            {
                if (empty_slots[i].sprite == emptyIcon)
                {
                    max = i;
                    empty_slots[i].sprite = Icons[newIcon];
                    empty_slots[i].transform.gameObject.GetComponent<HintShower>().objectType = newIcon;
                }
            }
            StartCoroutine(Reset());
        }
    }

    IEnumerator Reset()
    {
        yield return new WaitForSeconds(0.01f);
        iconUpdate = false;
        max = empty_slots.Length;
    }

    public void back()
    {
        InventoryMenu.SetActive(false);
        Pausemenu.SetActive(true);
    }
}
