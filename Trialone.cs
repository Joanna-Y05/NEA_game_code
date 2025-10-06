using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Trialone : MonoBehaviour
{
    public GameObject questpanel;
    public int NextScene;
    //public bool started = false;
    public GameObject player;
    public int trialNumber;
    public GameObject ingameUI;

    private void Update()
    {if (gameObject.tag != "game manager")
        {
            if (PlayerData.questProgress == 0.12f)
            {
                gameObject.GetComponent<Collider>().enabled = true;
            }
            else
            {
                gameObject.GetComponent<Collider>().enabled = false;
            }
        }

       if(SceneManager.GetActiveScene().buildIndex == 4)
        {
            ingameUI.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            questpanel.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            questpanel.SetActive(false);
        }
    }

    public void StartQuest()
    {

        //started = true;
        saveData.saving = true;
        SceneManager.LoadScene(NextScene);
        if(SceneManager.GetActiveScene().buildIndex == NextScene)
        {
            saveData.loading = true;
        }
    }

    public void EndingQuest()
    {
        saveData.saving = true;
        SceneManager.LoadScene(3);
        if(SceneManager.GetActiveScene().buildIndex == 3)
        {
            saveData.loading = true;
            if(trialNumber == 1)
            {
                player.transform.position = new Vector3(327.0004f, 1.431176f, -5.49278f);
            }
            if(trialNumber == 2)
            {
                player.transform.position = new Vector3(402.8232f, 93.41203f, -367.3989f);
            }
            
        }
    }
}
