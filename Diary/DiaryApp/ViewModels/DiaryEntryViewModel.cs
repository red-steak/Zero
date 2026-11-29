using AvaloniaEdit.Utils;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;

namespace DiaryApp.ViewModels;

public partial class DiaryEntryViewModel: ViewModelBase
{
    public DiaryEntryViewModel(DiaryListViewModel diaryListViewModel)
    {
        DiaryListViewModel = diaryListViewModel;
    }

    public DiaryListViewModel DiaryListViewModel { get; }

    [ObservableProperty] string _fileName = Guid.NewGuid().ToString(); 
    [ObservableProperty] DateTime _date  = DateTime.Now;
    [ObservableProperty] DateTimeOffset? _dateOffset;
    [ObservableProperty] string _markdownContent = string.Empty;
    [ObservableProperty] string _note = string.Empty;
    [ObservableProperty] WorkKindItem? _workDayKind;
    [ObservableProperty] ObservableCollection<Tag> _tags = [];
    [ObservableProperty] bool? _trip = false;
    [ObservableProperty] bool _freeTimeActivity = false;
    [ObservableProperty]
    private string _newTagInput = string.Empty;

    public AttributesViewModel Attributes { get; } = new();

    // Tato metoda se automaticky zavolá pokaždé, když se změní NewTagInput (díky CommunityToolkitu)
    partial void OnNewTagInputChanged(string value)
    {

        if (string.IsNullOrEmpty(value)) return;

        // Pokud uživatel napsal čárku, okamžitě oddělíme tag
        if (value.Contains(','))
        {
            var parts = value.Split(',', 2); // Rozdělíme na první část a zbytek
            var tagCandidate = parts[0].Trim();

            if (!string.IsNullOrEmpty(tagCandidate))
            {
                AddSingleTag(tagCandidate);
            }

            // Zbytek textu (pokud uživatel napsal víc naráz) vrátíme zpět do inputu
            NewTagInput = parts.Length > 1 ? parts[1].TrimStart() : string.Empty;
        }
    }    

    [RelayCommand]
    private void AddTag()
    {
        if (string.IsNullOrWhiteSpace(NewTagInput)) return;

        // Podpora pro vložení více tagů oddělených čárkou (např. paste)
        var rawTags = NewTagInput.Split(',', StringSplitOptions.RemoveEmptyEntries);
        foreach (var rawTag in rawTags)
        {
            AddSingleTag(rawTag);
        }

        NewTagInput = string.Empty;
    }

    private void AddSingleTag(string rawTag)
    {
        var trimmedTag = rawTag.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(trimmedTag)) return;

        // Přidání do aktuálního zápisu
        if (!Tags.Any(x => x.Value == trimmedTag))
        {
            Tags.Add(new Tag(trimmedTag, this));
        }

        var allTags = DiaryListViewModel.MainViewModel.AllTags;

        // Přidání do globálního našeptávače
        if (!allTags.Any(x => x.Value == trimmedTag))
        {
            allTags.Add(new Tag(trimmedTag, this));
        }
    }

    [RelayCommand]
    private void RemoveTag(Tag tag)
    {
        var allTags = DiaryListViewModel.MainViewModel.AllTags;
        var entries = DiaryListViewModel.Entries;
        int usageCount = entries.Count(e => e.Tags.Any(t => t.Value == tag.Value));
        if (usageCount == 1)
        {
            var tagToRemove = allTags.FirstOrDefault(t => t.Value == tag.Value);
            if (tagToRemove is not null)
            {
                allTags.Remove(tagToRemove);
            }
        }

        var t = Tags.FirstOrDefault(x => x.Value == tag.Value);
        if (t is not null)
        {
            Tags.Remove(t);
        }
    }

    partial void OnMarkdownContentChanged(string value)
    {
        // Aktualizovat HTML náhled, když se změní Markdown obsah
        HtmlContent = Markdig.Markdown.ToHtml(value ?? string.Empty);
        EditorViewModel.MarkdownText = value ?? string.Empty;
    }

    partial void OnDateChanged(DateTime value)
    {
        _dateChanging = true;
        try
        {
            DateOffset = new DateTimeOffset(value.Date);
        }
        finally
        {
            _dateChanging = false;
        }
    }

    bool _dateChanging = false;

    partial void OnDateOffsetChanged(DateTimeOffset? value)
    {
        if (!_dateChanging && value.HasValue)
        {
            Date = Convert.ToDateTime(value.Value.Date);
        }
    }

    partial void OnHtmlContentChanged(string value)
    {
        // Můžete zde přidat logiku, pokud chcete reagovat na změny HTML obsahu
        EditorViewModel.HtmlPreview = value;
    }

    [ObservableProperty] string _htmlContent = string.Empty;
    [ObservableProperty] bool _isDirty = false;
    [ObservableProperty] DiaryEditorViewModel _editorViewModel = new();
}
