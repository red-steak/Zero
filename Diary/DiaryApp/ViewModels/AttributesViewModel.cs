using CommunityToolkit.Mvvm.ComponentModel;

namespace DiaryApp.ViewModels
{
    public partial class AttributesViewModel: ViewModelBase
    {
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
