using CommunityToolkit.Mvvm.ComponentModel;
using DiaryApp.Enums;

namespace DiaryApp.ViewModels
{
    public partial class WorkKindItem: ViewModelBase
    {
        [ObservableProperty] string _name;
        [ObservableProperty] WorkKind _value;
        public WorkKindItem(string name, WorkKind value)
        {
            Name = name;
            Value = value;
        }
    }
}
