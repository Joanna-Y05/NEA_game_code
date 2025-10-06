using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class saveArea : MonoBehaviour
{
    public GameObject SaveAreaPanel;

    void Start()
    {
        SaveAreaPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {//checks if the player is within the save area
        if (other.CompareTag("Player"))
        {
            PauseMenu.CanSave = true;
            SaveAreaPanel.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {//checks if the player has left the save area
        if (other.CompareTag("Player"))
        {
            PauseMenu.CanSave = false;
            SaveAreaPanel.SetActive(false);
        }
       
    }
}
