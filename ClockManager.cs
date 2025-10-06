using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GameUtils.Systems.DateTime; //uses the namespace created for the time manager

public class ClockManager : MonoBehaviour
{
    //skybox material slots
    public Material skyboxone;
    public Material skyboxtwo;
    public Material skyboxthree;
    public Material skyboxfour;

    //used in conditional statements to check what time it is
    public int timeofDay;

    //game objects of the different time of day images
    public GameObject dawn, day, night, evening;

    //text components for the clock UI and calender UI
    public Text Date, Time, Season, Week;


    private void OnEnable() //when date time changed is enabled
    {
        TimeManager.OnDateTimeChanged += UpdateDateTime;
    }

    private void OnDisable()
    {
        TimeManager.OnDateTimeChanged -= UpdateDateTime;
    }

    private void UpdateDateTime(DateTime dateTime)
    { //this is the update driver for the different times showing along with the dates
        Date.text = dateTime.DateToString();
        Time.text = dateTime.TimeToString();
        Season.text = dateTime.Season.ToString();
        Week.text = $"Week: {dateTime.CurrentWeek}";

        if(dateTime.Hour > 18 || dateTime.Hour < 6)
        {// if time is night
            timeofDay = 3;
            RenderSettings.skybox = skyboxfour;

            
        }
        else if (dateTime.Hour >= 6 && dateTime.Hour <= 12)
        { //if time is dawn
            timeofDay = 0;
            RenderSettings.skybox = skyboxone;


        }
        else if (dateTime.Hour > 12 && dateTime.Hour < 16)
        { //if time is afternoon
            timeofDay = 1;
            RenderSettings.skybox = skyboxtwo;


        }
        else if (dateTime.Hour > 16 && dateTime.Hour < 18)
        { //if time is evening
            timeofDay = 2;
            RenderSettings.skybox = skyboxthree;


        }



    }

    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        //used to disable and enable the correct time of day image
        if(timeofDay == 3)
        {
            night.SetActive(true);
            dawn.SetActive(false);
            evening.SetActive(false);
            day.SetActive(false);
        }
        else if (timeofDay == 0)
        {
            dawn.SetActive(true);
            night.SetActive(false);
            day.SetActive(false);
            evening.SetActive(false);

        }
        else if (timeofDay == 1)
        {
           
           
            day.SetActive(true);
            evening.SetActive(false);
            dawn.SetActive(false);
            night.SetActive(false);
        }
        else if (timeofDay == 2)
        {
          
            evening.SetActive(true);
            day.SetActive(false);
            dawn.SetActive(false);
            night.SetActive(false);
        }
    }
}
