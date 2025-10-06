using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutSceneTrigger : MonoBehaviour
{

    public GameObject CutsceneObjects; //the gameobject it will set active
    public float quest; //allows for a quest where the collider is active to be set

    private void Update()
    {
        if(PlayerData.questProgress == quest)
        {
            gameObject.GetComponent<Collider>().enabled = true;
            //if the collider is active, it will act as a trigger and set next cutscene to be active
        }
        else
        {
            gameObject.GetComponent<Collider>().enabled = false;
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) //check if collided object is the player
        {
            CutsceneObjects.SetActive(true);
        }  
    }
}
