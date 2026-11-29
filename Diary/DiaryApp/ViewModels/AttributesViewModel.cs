using CommunityToolkit.Mvvm.ComponentModel;
using DiaryApp.Models;

namespace DiaryApp.ViewModels
{
    public partial class AttributesViewModel: ViewModelBase
    {

        public void AssignAtributtes(Attributes a)
        {
            MorningCraving = a.MorningCraving;
            MorningMood = a.MorningMood;
            DayCraving = a.DayCraving;
            DayMood = a.DayMood;
            EveningCraving = a.EveningCraving;
            EveningMood = a.EveningMood;
            NightCraving = a.NightCraving;
            NightMood = a.NightMood;
        }

        [ObservableProperty] double _morningMood;
        [ObservableProperty] double _dayMood;
        [ObservableProperty] double _eveningMood;
        [ObservableProperty] double _nightMood;
        [ObservableProperty] double _morningCraving;
        [ObservableProperty] double _dayCraving;
        [ObservableProperty] double _eveningCraving;
        [ObservableProperty] double _nightCraving;
    }
}
