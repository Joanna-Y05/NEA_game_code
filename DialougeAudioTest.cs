using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialougeAudioTest : MonoBehaviour
{
    public AudioSource AudioPlayer;

    public AudioClip[] AudioArray;

    public string text;
    public Text Dialouge;

    public int index;
    // Start is called before the first frame update
    void Start()
    {
        text = Dialouge.text.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        foreach (char c in text)
        {
            index = char.ToUpper(c) - 65;

            if(index < 0)
            {
                index = 26; //silence
            }
        }

        AudioPlayer.clip = AudioArray[index];
        AudioPlayer.Play();
        
    }
}
