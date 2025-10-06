using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Quest0 : MonoBehaviour
{
    public GameObject player;
    public GameObject cutscene1;
    public GameObject trigger2;
    public GameObject cutscene2;
    public GameObject EndofScene2;
    public GameObject elder;
    public GameObject next;
    public GameObject questFinished;
    public GameObject Apples;
    public GameObject weapons;
    public GameObject enterhousepoint;
    public GameObject cutscene3;
    public GameObject realLight;
    public GameObject animationLight;
    public GameObject stars;
    public GameObject ingameUI;
    public Material night;
    public GameObject cutscene5;
    public GameObject endofC5;
    public GameObject endofc6;
    public GameObject endofc7;
    public GameObject windcubes;
    public GameObject cutscene6;
    public GameObject finalboss;
    public GameObject endofc8;
    public GameObject end;
    public GameObject cutscene8;






    // Update is called once per frame
    void Update()
    {
        //quest 0.0
        if (PlayerData.questProgress == 0.0f)
        {
            ingameUI.SetActive(false);
            cutscene1.SetActive(true);
            player.transform.position = new Vector3(-339.5f, -19.2f, -149.3f);
            //sets the player location to a specific place
        }
        else
        {
            cutscene1.SetActive(false);
            player.transform.position = new Vector3(PlayerData.Position.x, PlayerData.Position.y, PlayerData.Position.z);
            player.SetActive(true);
        }
        if (player.activeSelf == true && PlayerData.questProgress == 0.0f)
        {
            trigger2.SetActive(true);
            PlayerData.questProgress = 0.1f; //increases the quest progress
        }

        //quest 0.1
        if (PlayerData.questProgress == 0.1f)
        {
            if (EndofScene2.activeSelf == true && PlayerData.questProgress == 0.1f)
            {
                cutscene2.SetActive(false);
                PlayerData.questProgress = 0.2f;
            }
        }

        //quest 0.2
        if (PlayerData.questProgress == 0.2f)
        {
            if (next.activeSelf == true)
            {
                PlayerData.questProgress = 0.3f;
            }
        }

        //quest 0.3
        if (PlayerData.questProgress == 0.3f)
        {
            ingameUI.SetActive(true);
            Apples.SetActive(true);
            if (inventoryMenu.apple == 3) //checks if apples have been fetched
            {
                questFinished.SetActive(true);
                StartCoroutine(Wait());
                PlayerData.questProgress = 0.35f;

            }

        }

        if (PlayerData.questProgress == 0.35f)
        {
            if (Dialouge.talked == true)
            {
                weapons.SetActive(true);
                PlayerData.questProgress = 0.4f;
                Dialouge.talked = false; //checks if dialouge has ended
            }
        }

        //quest 0.4
        if (PlayerData.questProgress == 0.4f)
        {

            if (PlayerData.EnemiesInGame == 0)
            {
                questFinished.SetActive(true);
                StartCoroutine(Wait());
                PlayerData.questProgress = 0.5f;
            }

        }

        //quest 0.5
        if (PlayerData.questProgress == 0.5f)
        {
            if (Dialouge.talked == true)
            {
                cutscene3.SetActive(true);
                if (enterhousepoint.activeSelf == true)
                {
                    PlayerData.questProgress = 0.6f;
                    Dialouge.talked = false;
                }

            }
        }

        if (PlayerData.questProgress == 0.6f)
        {
            enterhousepoint.SetActive(true);
            cutscene3.SetActive(false);
            if (animationLight.activeSelf == true)
            {
                ingameUI.SetActive(false);
                if (stars.activeSelf == true)
                {
                    RenderSettings.skybox = night;
                    PlayerData.questProgress = 0.7f;
                }
            }
        }

        if (PlayerData.questProgress == 0.7f)
        {

            ingameUI.SetActive(true);
            realLight.SetActive(true);

            if (Dialouge.talked == true)
            {
                ingameUI.SetActive(false);
                cutscene5.SetActive(true);
                if (endofC5.activeSelf == true)
                {
                    ingameUI.SetActive(true);
                    PlayerData.questProgress = 0.8f;
                    Dialouge.talked = false;
                }

            }
        }

        if (PlayerData.questProgress == 0.8f)
        {
            if (Dialouge.talked == true)
            {
                PlayerData.questProgress = 0.9f;
                Dialouge.talked = false;
            }
        }

        if (PlayerData.questProgress == 0.9f)
        {
            if (endofc6.activeSelf == true)
            {
                PlayerData.questProgress = 0.11f;
                cutscene6.SetActive(false);
            }
        }
        if (PlayerData.questProgress == 0.11f)
        {
            if (endofc7.activeSelf == true)
            {
                PlayerData.questProgress = 0.12f;
            }
        }

        if (PlayerData.questProgress == 0.12f) //collect three wind cubes
        {
            windcubes.SetActive(true);
            if (inventoryMenu.windcube == 3)
            {
                PlayerData.questProgress = 0.13f;
                finalboss.SetActive(true);
            }
        }
        if (PlayerData.questProgress == 0.13f) //boss battle
        {
            

            if (inventoryMenu.windcube == 4)
            {
                PlayerData.questProgress = 0.14f;
            }
        }
        if (PlayerData.questProgress == 0.14f)
        {
            if (cutscene8.activeSelf == true)
            {
                ingameUI.SetActive(false);
            }
            if (endofc8.activeSelf == true)
            {
                PlayerData.questProgress = 0.15f;

            }
        }

        if(end.activeSelf == true)
        {
            Time.timeScale = 0f;
        }






    }

    public void endofDemo()
    { //for calling the main menu
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(2f);
        questFinished.SetActive(false);

    }


}