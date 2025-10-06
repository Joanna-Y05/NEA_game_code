using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class ActiveBlockers : MonoBehaviour
{
    public float quest;
    public GameObject QuestBlockPanel;

    // Update is called once per frame
    void Update()
    {
        if (PlayerData.questProgress == quest)
        {
            gameObject.GetComponent<Collider>().enabled = true;
        }
        else
        {
            gameObject.GetComponent<Collider>().enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            QuestBlockPanel.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            QuestBlockPanel.SetActive(false);
        }
    }


}
