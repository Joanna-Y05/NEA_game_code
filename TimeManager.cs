using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace GameUtils.Systems.DateTime 
{
    public class TimeManager : MonoBehaviour
    {
        //variables for saving
        public static int hour2;
        public static int dateInMonth2;
        public static int season2;
        public static int year2;
        public static int minutes2;

        //settings to be set in the Unity inspector
        [Header("Date and Time Settings")]
        [Range(1, 28)]
        public int dateInMonth; //to set current date
        [Range(1, 4)]
        public int season; //to set current season
        [Range(1, 99)]
        public int year; //to set current year
        [Range(0, 24)]
        public int hour; // to set hour in day
        [Range(0, 6)]
        public int minutes; //to set minute in day

        private DateTime DateTime; //DateTime variable

        [Header("Tick Settings")] //to set increment of time
        public int TickMinutesIncrease = 10; //amount of minutes every tick increases
        public float TimeBetweenTicks = 1; //seconds taken to increase time 
        private float currentTimeBetweenTicks = 0;

        public static UnityAction<DateTime> OnDateTimeChanged; //event system to check if dat time has changed

        private void Awake()
        {

            DateTime = new DateTime(dateInMonth, season - 1, year, hour, minutes * 10);
            //this sets the date time when the game is run on wake
            Debug.Log($"New Years Day: {DateTime.NewYearsDay(1)}");
            Debug.Log($"Summer Solstice: {DateTime.SummerSolstice(4)}");
            Debug.Log($"Harvest: {DateTime.Harvest(10)}");
            Debug.Log($"Start of a Season: {DateTime.StartOfSeason(1,3)}");
            Debug.Log($"Starting of Winter: {DateTime.StartOfWinter(3)}");
        }

        private void Start()
        {
            OnDateTimeChanged?.Invoke(DateTime); //if this has been invoked it sets the date time
            
                hour = hour2;
                dateInMonth = dateInMonth2;
                season = season2;
                year = year2;
                minutes = minutes2;        
        }

        private void Update()
        {
            currentTimeBetweenTicks += Time.deltaTime; 
            //this conditional statement increments the ticks
            if(currentTimeBetweenTicks >= TimeBetweenTicks)
            {
                currentTimeBetweenTicks = 0;
                Tick();
            }

            //for saving the time
            if(saveData.saving == true)
            {
                hour2 = hour;
                dateInMonth2 = dateInMonth;
                season2 = season;
                year2 = year;
                minutes2 = minutes;
            }
            

        }

        void Tick()
        {
            AdvanceTime();
        }

        void AdvanceTime()
        {
            DateTime.AdvanceMinutes(TickMinutesIncrease);

            OnDateTimeChanged?.Invoke(DateTime);
        }
    }

    [System.Serializable]

    public struct DateTime
    {
        #region Fields
        public Days day;
        public int date;
        public int year;

        public int hour;
        public int minutes;

        public Season season;

        public int totalNumDays;
        public int totalNumWeeks;
        #endregion

        #region Properties
        public Days Day => day;
        public int Date => date;
        public int Hour => hour;
        public int Minutes => minutes;
        public Season Season => season;
        public int Year => year;
        public int TotalNumDays => totalNumDays;
        public int TotalNumWeeks => totalNumWeeks;
        public int CurrentWeek => totalNumWeeks % 16 == 0 ? 16 : totalNumWeeks % 16;
        #endregion

        #region Constructors
        public DateTime(int date, int season, int year, int hour, int minutes)
        { //sets the date and time in the system
            this.day = (Days)(date % 7);
            if (day == 0) day = (Days)7;
            this.date = date;
            this.season = (Season)season;
            this.year = year;

            this.hour = hour;
            this.minutes = minutes;

            totalNumDays = date + (28 * (int)this.season) + (112 * (year - 1));

            totalNumWeeks = 1 + totalNumDays / 7;
        }

        #endregion

        #region Time Advancement

        public void AdvanceMinutes(int SecondsToAdvanceBy)
        {//used to advance minutes
            if(minutes + SecondsToAdvanceBy >= 60)
            {
                minutes = (minutes + SecondsToAdvanceBy) % 60;
                AdvanceHour();
            }
            else
            {
                minutes += SecondsToAdvanceBy;
            }
        }

        private void AdvanceHour()
        {//used to advance hours
            if((hour + 1) == 24)
            {
                hour = 0;
                AdvanceDay();
            }
            else
            {
                hour++;
            }

        }

        private void AdvanceDay()
        {//used to advance days
            if(day + 1 > (Days)7)
            {
                day = (Days)1;
                totalNumWeeks++;
            }
            else
            {
                day++;
            }

            date++;

            if(date % 29 == 0)
            {
                AdvanceSeason();
                date = 1;
            }

            totalNumDays++;

        }

        private void AdvanceSeason()
        {
            if (Season == Season.Winter)
            {
                season = Season.Spring;
                AdvanceYear();
            }
            else season++;
        }

        private void AdvanceYear()
        {
            date = 1;
            year++;
        }

        #endregion


        #region Bool Checks

        

        public bool IsNight()
        {
            //TimeManager.timeofDay = 3;
            return hour > 18 || hour < 6;
            
        }

        public bool IsMorning()
        {
            //TimeManager.timeofDay = 0;
            return hour >= 6 && hour <= 12;
        }

        public bool IsAfternoon()
        {
            //TimeManager.timeofDay = 1;
            return hour > 12 && hour < 16;
        }

        public bool IsEvening()
        {
            //TimeManager.timeofDay = 2;
            return hour > 16 && hour < 18;
        }

        public bool IsWeekend()
        {
            return day > Days.fri ? true : false;
        }

        public bool IsParticularDay(Days _day)
        {
            return day == _day;
        }

        #endregion

        #region Key Dates

        public DateTime NewYearsDay(int year)
        {
            if (year == 0) year = 1;
            return new DateTime(1, 0, year, 6, 0);
        }
        public DateTime SummerSolstice(int year)
        {
            if (year == 0) year = 1;
            return new DateTime(28, 1, year, 6, 0);
        }
        public DateTime Harvest(int year)
        {
            if (year == 0) year = 1;
            return new DateTime(28, 2, year, 6, 0);
        }

        #endregion

        #region Start of Season

        public DateTime StartOfSeason(int season, int year)
        {
            season = Mathf.Clamp(season, 0, 3);
            if (year == 0) year = 1;

            return new DateTime(1, season, year, 6, 0);
        }
        public DateTime StartOfSpring(int year)
        {
            return StartOfSeason(0, year);
        }
        public DateTime StartOfSummer(int year)
        {
            return StartOfSeason(1, year);
        }
        public DateTime StartOfAutumn(int year)
        {
            return StartOfSeason(2, year);
        }
        public DateTime StartOfWinter(int year)
        {
            return StartOfSeason(3, year);
        }


        #endregion

        #region To Strings


        public override string ToString()
        {
            return $"Date: {DateToString()} Season: {season.ToString()} Time: {TimeToString()}" +
                $"\nTotal Days: {totalNumDays} | Total Weeks: {totalNumWeeks}";
        }

        public string DateToString()
        {
            return $"{Day} {Date} {Year.ToString("D2")}";
        }

        public string TimeToString()
        {
            int adjustedHour = 0;
            //this is used to make sure the clock is in 12 hr form
            if (hour == 0)
            {
                adjustedHour = 12;
            }
            else if(hour == 24)
            {
                adjustedHour = 12;
            }
            else if(hour >= 13)
            {
                adjustedHour = hour - 12;
            }
            else
            {
                adjustedHour = hour;
            }
            //used to set either AM or PM on the clock 
            string AmPm = hour == 0 || hour < 12 ? "am" : "pm";
            return $"{adjustedHour.ToString("D2")}:{minutes.ToString("D2")} {AmPm}";
        }



        #endregion

    }

    [System.Serializable]
    public enum Days
    { //stores the days of the week
        NULL = 0,
        mon = 1,
        tue = 2,
        wed = 3,
        thu = 4,
        fri = 5,
        sat = 6,
        sun = 7
    }

    [System.Serializable]
    public enum Season
    { // stores the seasons
        Spring = 0,
        Summer = 1,
        Autumn = 2,
        Winter = 3
    }
}
