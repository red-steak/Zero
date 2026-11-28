using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiaryApp.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace DiaryApp.ViewModels;

public partial class DiaryListViewModel : ObservableObject
{
    public MainViewModel MainViewModel { get; }

    public DiaryListViewModel(MainViewModel main) => MainViewModel = main;

    public List<WorkKindItem> WorkKinds { get; } =
    [
    new WorkKindItem("Nedefinováno", WorkKind.Undefined),
        new WorkKindItem("Bez práce", WorkKind.NoWork),
        new WorkKindItem("Ranní směna", WorkKind.MorningShift),
        new WorkKindItem("Odpolední směna", WorkKind.AfternoonShift),
        new WorkKindItem("Noční směna", WorkKind.NightShift),
        new WorkKindItem("Celý den", WorkKind.FullDay),
        new WorkKindItem("Ranní a večerní směna", WorkKind.MorningAndEveningShift)
    ];


    [ObservableProperty]
    private ObservableCollection<DiaryEntryViewModel> _entries = [];

    [ObservableProperty]
    private DiaryEntryViewModel? _selectedEntry;

    [RelayCommand]
    void RemoveItem(DiaryEntryViewModel entry)
    {
        Entries.Remove(entry);
        MainViewModel.MessInfo($"Záznam: {entry.Date:D} byl odebrán!");
        if (SelectedEntry == entry)
        {
            SelectedEntry = Entries.FirstOrDefault(x => x.Date >= entry.Date) ?? 
                Entries.LastOrDefault(x => x.Date <= entry.Date);
        }
        MainViewModel.MessSelected(SelectedEntry);
    }

    public event Action<DiaryEntryViewModel>? EntrySelected;

    partial void OnSelectedEntryChanged(DiaryEntryViewModel? value)
    {
        if (value != null)
        {
            EntrySelected?.Invoke(value);
        }
    }

    [RelayCommand]
    void Sort()
    {
        Entries = [..Entries.OrderByDescending(x => x.Date)];
    }

    [RelayCommand]
    private void CreateNewEntry()
    {
        var date = DateTime.Now;
        var czechCulture = CultureInfo.GetCultureInfo("cs-CZ");
        var newEntry = new DiaryEntryViewModel(this)
        {
            Date = date,
            MarkdownContent = $"# Dnes je {date.ToString("d. MMM dddd [yyyy]", czechCulture)}"
        };
        Entries.Insert(0, newEntry);
        SelectedEntry = newEntry;

        var mess = $"Vytvořen první záznam: {SelectedEntry?.Date.ToLongDateString()} -> {SelectedEntry?.FileName}";
        MainViewModel.MessExecuted(mess);

    }
}
