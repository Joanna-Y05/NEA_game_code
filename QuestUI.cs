using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestUI : MonoBehaviour
{
    //for in-game UI
    public Text chapter;
    public int verse;
    public Text questTitle;
    public Text questDetails;

    //for journal UI
    public Text QuestName;
    public Text QuestGiver;
    public Text Objective;



    // Start is called before the first frame update
    void Start()
    {
        chapter.text = "Chapter 1 : Verse " + verse.ToString();
        questTitle.text = null;
        questDetails.text = null;
    }

    // Update is called once per frame
    void Update()
    {
        //if(PlayerData.questProgress < 1)

        verse = 1;
        chapter.text = "Chapter 0 : Verse " + verse.ToString();
        if (PlayerData.questProgress == 0.1f)
        { //sets quest UI
            questTitle.text = "New Beginnings";
            questDetails.text = "- find Highwinds village";
            QuestName.text = questTitle.text;
            QuestGiver.text = "???";
            Objective.text = "a mysterious voice, woke you from your deep slumber, its instructions were to find an elder in the village south of the fountain";
        }
        else if (PlayerData.questProgress == 0.2f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- talk to the elder";
            QuestName.text = questTitle.text;
            QuestGiver.text = "???";
            Objective.text = "you managed to find the village the voice told you about, you should try to talk to the elder next to the well";
        }
        else if (PlayerData.questProgress == 0.3f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- find 3 apples \n apples found: " + inventoryMenu.apple.ToString();
            QuestName.text = questTitle.text;
            QuestGiver.text = "Elder";
            Objective.text = "the elder asked that you find her three apples around the town";
        }
        else if (PlayerData.questProgress == 0.35f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- find 3 apples \n apples found: 3 ";
            QuestName.text = questTitle.text;
            QuestGiver.text = "Elder";
            Objective.text = "the elder asked that you find her three apples around the town";
        }
        else if (PlayerData.questProgress == 0.4f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- defeat 4 enemies in the rock valley \n enemies left: " + PlayerData.EnemiesInGame.ToString();
            QuestName.text = questTitle.text;
            QuestGiver.text = "Elder Lucia";
            Objective.text = "the elder has given you a real task to prove your strength, she said to go into the valley of rocks and defeat all the monsters who have been terrorising the villagers";
        }
        else if (PlayerData.questProgress == 0.5f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- go back to talk to the elder";
            QuestName.text = questTitle.text;
            QuestGiver.text = "Elder Lucia";
            Objective.text = "now you have completed the task she set you, go back to the elder and confirm your victory";
        }
        else if (PlayerData.questProgress == 0.6f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- rest up in your new home";
            QuestName.text = questTitle.text;
            QuestGiver.text = "Elder Lucia";
            Objective.text = "it seems the elder thinks you need to rest up before she explains what is going on, rest up in the house she told you to use.";
        }
        else if (PlayerData.questProgress == 0.7f || PlayerData.questProgress == 0.8f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- talk to the elder";
            QuestName.text = questTitle.text;
            QuestGiver.text = "Elder Lucia";
            Objective.text = "now you are all rested, it would be best to talk to Elder Lucia";
        }
        else if (PlayerData.questProgress == 0.9f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- go and explore the ruins nearby";
            QuestName.text = questTitle.text;
            QuestGiver.text = "Elder Lucia";
            Objective.text = "after explaining to you what a champion is and their role in the world, elder Lucia sent you to the ruins near by to try and find the guardian of the Highwinds";
        }
        else if (PlayerData.questProgress == 0.11f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- go into the ruins and look for the fountain where the wind guardian resides";
            QuestName.text = questTitle.text;
            QuestGiver.text = "Elder Lucia";
            Objective.text = "enter the temple ruins and find the fountain where the wind guardian resides";
        }
        else if (PlayerData.questProgress == 0.12f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- complete the four trials of the Highwinds \n trials completed: " + inventoryMenu.windcube;
            QuestName.text = questTitle.text;
            QuestGiver.text = "guardian of the Highwinds";
            Objective.text = "the guardian has told you to complete the four wind trials to collect the fragments of her body which have been condensed into wind cubes";
        }
        else if (PlayerData.questProgress == 0.13f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- complete the four trials of the Highwinds \n trials completed: 3 \n - go and get the last wind cube";
            QuestName.text = questTitle.text;
            QuestGiver.text = "guardian of the Highwinds";
            Objective.text = "you have completed 3 out of the 4 trials so far, now it is time to collect the last wind cube";
        }
        else if (PlayerData.questProgress == 0.14f)
        {
            questTitle.text = "New Beginnings";
            questDetails.text = "- return the wind cubes to the guardian in the fountain";
            QuestName.text = questTitle.text;
            QuestGiver.text = "guardian of the Highwinds";
            Objective.text = "now you have collected all the wind cubes, return them to the guardian";
        }

    }
}
