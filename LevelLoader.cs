using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.UI; //reference to Unity UI library

public class LevelLoader : MonoBehaviour
{
    public Slider load; //allows me to manipulate the slider values
    public Text percentage; //allows for text manipulation


    public static int sceneIndex;

    IEnumerator LoadAsynchronously (int sceneIndex) 
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex); 
        //loading something asynchronously means to load it in the background
        while (!operation.isDone)
        {
            //this is to change the slider and percentage value displayed through the UI
            float progress = Mathf.Clamp01(operation.progress / .9f);
            load.value = progress;
            percentage.text = progress * 100f + "%";
            yield return null;
        }
       
    }
    IEnumerator Wait()
    {
        yield return new WaitForSeconds(5f);
        
    }
    void Start() //run when scene first ran
    {
        StartCoroutine(Wait());
        //first starts the coroutine to display the scene for 5 seconds before starting to load the next scene
        StartCoroutine(LoadAsynchronously(sceneIndex));
        
        
    }

 
}
