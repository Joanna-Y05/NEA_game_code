using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dialouge : MonoBehaviour
{
    public Text currentText;
    public Text currentName;
    public static bool talked =  false;
    public int type; // this is used to tell if the dialouge running is a quest starting dialouge cue

    
    public int i = 0;


    public string[] dialougePanels; //array which holds all the strings to be said in this conversation
    public string[] nameOrders; //array which holds all the corresponding speakers of these strings

    public void Start()
    {
        if(type == 2)
        {
            talked = false;
        }
        currentText.text = dialougePanels[i]; //sets current text to be the string in the index 0
        currentName.text = nameOrders[i]; //does the same for the current name
    }

    public void nextPanel()
    {
        if(type == 2)
        {
            talked = false; //resets the talked bool
        }
        if (i < dialougePanels.Length && i < nameOrders.Length) //iterates the dialouge text for every index in either array
        {
            currentText.text = dialougePanels[i];
            currentName.text = nameOrders[i];
            i++; //increments i, so next dialouge shows
        }
        else //this is to end the dialouge 
        {
            if(type == 2)
            {
                talked = true;
            }
            gameObject.SetActive(false);
        }

    }

}
