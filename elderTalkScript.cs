using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class elderTalkScript : MonoBehaviour
{
    public GameObject convo1;
    public GameObject questPanel;
    // Update is called once per frame

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if(PlayerData.questProgress == 0.2)
            {
                convo1.SetActive(true);
            }
            
        }
    }
}
