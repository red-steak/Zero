using CommunityToolkit.Mvvm.ComponentModel;

namespace DiaryApp.ViewModels
{
    public partial class Tag : ViewModelBase
    {
        public Tag(string value, DiaryEntryViewModel entry)
        {
            Value = value;
            Entry = entry;
        }

        [ObservableProperty] string _value = string.Empty;
        public DiaryEntryViewModel Entry { get; set; }
        override public string ToString()
        {
            return Value;
        }
    }
}
