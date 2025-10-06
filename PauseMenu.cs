using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class PauseMenu : MonoBehaviour
{
    public bool GamePaused = false;
    
    //new implemented area
    public GameObject JournalUI;
    public GameObject pausemenuUI;
    public GameObject OptionsMenuUI;
    public GameObject InventoryUI;
    public GameObject STATUIInGame;
    public GameObject STATmenuUI;
    public GameObject MapMenuUI;
    public GameObject CalendarUI;

    //new saving stuff

    public static bool CanSave = false;
    public GameObject SavingGif;
    public Button SaveButton;

    void Start()
    {
        SavingGif.SetActive(false);
        CanSave = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GamePaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        if(CanSave == false)
        {
            SaveButton.interactable = false;
        }
        else
        {
            SaveButton.interactable = true;
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1f);
        SavingGif.SetActive(false);
    }

    public void Resume()
    {
        JournalUI.SetActive(false);
        Time.timeScale = 1f;
        GamePaused = false;
        STATUIInGame.SetActive(true);
    }

    public void Pause()
    {
        JournalUI.SetActive(true);
        Time.timeScale = 0f;
        GamePaused = true;
        STATUIInGame.SetActive(false);
        pausemenuUI.SetActive(true);
    }

    public void MainmenuLoad()
    {
        Time.timeScale = 1f; //implemented line
        LevelLoader.sceneIndex = 0;
        SceneManager.LoadScene(1);

    }

    public void optionsMenu()
    {
        pausemenuUI.SetActive(false);
        STATmenuUI.SetActive(false);
        InventoryUI.SetActive(false);
        OptionsMenuUI.SetActive(true);
        MapMenuUI.SetActive(false);
        CalendarUI.SetActive(false);
    }

    public void SaveGame()
    {//function to save game
        saveData.saving = true;
        SavingGif.SetActive(true);
        StartCoroutine(Wait());
    }

    //new section

    public void InventoryMenu()
    {
        pausemenuUI.SetActive(false);
        InventoryUI.SetActive(true);
        STATmenuUI.SetActive(false);
        OptionsMenuUI.SetActive(false);
        MapMenuUI.SetActive(false);
        CalendarUI.SetActive(false);
    }

    public void pauseMenu()
    {
        pausemenuUI.SetActive(true);
        InventoryUI.SetActive(false);
        STATmenuUI.SetActive(false);
        OptionsMenuUI.SetActive(false);
        MapMenuUI.SetActive(false);
        CalendarUI.SetActive(false);
    }

    public void statMenu()
    {
        pausemenuUI.SetActive(false);
        InventoryUI.SetActive(false);
        STATmenuUI.SetActive(true);
        OptionsMenuUI.SetActive(false);
        MapMenuUI.SetActive(false);
        CalendarUI.SetActive(false);
    }

    public void mapMenu()
    {
        pausemenuUI.SetActive(false);
        InventoryUI.SetActive(false);
        STATmenuUI.SetActive(false);
        OptionsMenuUI.SetActive(false);
        MapMenuUI.SetActive(true);
        CalendarUI.SetActive(false);
    }

    public void CalenderMenu()
    {
        pausemenuUI.SetActive(false);
        InventoryUI.SetActive(false);
        STATmenuUI.SetActive(false);
        OptionsMenuUI.SetActive(false);
        MapMenuUI.SetActive(false);
        CalendarUI.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("quitting game");
    }
}