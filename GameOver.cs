using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{

    private int message;
    public Text Hintbox; //reference to text UI in-game

    public bool chosen;

    public void BackToMainMenu()
    {
        chosen = false;
        Time.timeScale = 1f;
        //when button is pressed the main menu is loaded
        LevelLoader.sceneIndex = 0;
        SceneManager.LoadScene(1);
        

    }

    void Update()
    {

        if (gameObject.activeSelf == true && chosen == false)
        { // if the game object this script is on is active and no message has been chosen, it will choose a message
            chooseMessage();
        }
    }

    public void chooseMessage() //function for it to choose a message
    {
        message = Random.Range(0, 4);

        if (message == 0)
        {
            Hintbox.text = "Maybe try to level up your character";
        }
        if (message == 1)
        {
            Hintbox.text = "Maybe try to equip a higher level weapon";
        }
        if (message == 2)
        {
            Hintbox.text = "Maybe try to do more damage by the bow before going into battle";
        }
        if (message == 3)
        {
            Hintbox.text = "Maybe try to run away";
        }

        chosen = true;

    }
}
