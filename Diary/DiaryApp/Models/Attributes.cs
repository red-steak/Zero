using DiaryApp.ViewModels;

namespace DiaryApp.Models
{
    public class Attributes
    {
        public double MorningMood { get; set; }
        public double DayMood { get; set; }
        public double EveningMood { get; set; }
        public double NightMood { get; set; }
        public double MorningCraving { get; set; }
        public double DayCraving { get; set; }
        public double EveningCraving { get; set; }
        public double NightCraving { get; set; }

        public Attributes AssignAttributes(AttributesViewModel a) 
        {
            MorningCraving = a.MorningCraving;
            MorningMood = a.MorningMood;
            DayCraving = a.DayCraving;
            DayMood = a.DayMood;
            EveningCraving = a.EveningCraving;
            EveningMood = a.EveningMood;
            NightCraving = a.NightCraving;
            NightMood = a.NightMood;

            return this;
        }
    }


}