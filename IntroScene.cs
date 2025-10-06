using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class IntroScene : MonoBehaviour
{
    public GameObject panel2;
    public GameObject panel3;

    private string input;

    public Text lastmessage;

    public bool nameChanged;

    public GameObject end;

    void Start()
    {
        nameChanged = false;
        end.SetActive(false);
    }

    void Update()
    {
        if(panel2.activeSelf == true && nameChanged == false)
        {
            Time.timeScale = 0f;   
        }
        else
        {
            Time.timeScale = 1f;
        }

        if(end.activeSelf == true)
        {
            LevelLoader.sceneIndex = 3; //sets loading screen to load level 3 (main game)
            SceneManager.LoadScene(1); //loads the loading screen
        }
    }

    public void changeName(string s)
    {
        input = s; //takes in the string input in the input field
        Time.timeScale = 1f;
        nameChanged = true;
        PlayerData.playerName = input; //sets player's name to be the input string
        Debug.Log(PlayerData.playerName); //to test if the player name was stored correctly
        lastmessage.text = "good luck on your journey " + (PlayerData.playerName).ToString() + ", we will meet again";
        //manipulates the text to include the player's name stored in the player data script
    }

}
