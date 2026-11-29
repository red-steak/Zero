using Avalonia.Platform.Storage;
using AvaloniaEdit.Utils;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using DiaryApp.Enums;
using DiaryApp.Messages;
using DiaryApp.Models;
using DiaryApp.Servicies;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DiaryApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    string _title = "Diary App";

    public DiaryListViewModel ListViewModel { get; }
    public ISettingsService Service { get; }
    public IFilesService FilesService { get; }

    private IMessenger _messeneger;

    public MainViewModel(IMessenger messenger, ISettingsService settingsService, IFilesService filesService)
    {
        Service = settingsService;
        FilesService = filesService;

        _messeneger = messenger;

        Messages.CollectionChanged += (o, e) =>
        {
            if (Messages.Any())
            {
                LastMessage = Messages.Last();
            }
        };

        ListViewModel = new(this);

        AllTags.CollectionChanged += (o, e) =>
        {
            AllTagsStrings.Clear();
            AllTagsStrings.AddRange(AllTags.Select(x => x.Value));
        };

    }

    [RelayCommand] void Exit()
    {
        _messeneger.Send<ExitMessage>(new());
    }

    [RelayCommand]
    void Minimalize()
    {
        _messeneger.Send<MinimalizeMessage>(new());
    }

    public ObservableCollection<Tag> AllTags { get; set; } = [];
    public ObservableCollection<string> AllTagsStrings { get; set; } = [];


    [RelayCommand] void OpenDocument()
    {
        var fileName = Path.Combine(Folder, "MyDiary.pdf");
        try
        {
            Process.Start(fileName);
        }
        catch (Exception ex)
        {
             MessError($"'MyDiary.pdf' neexistuje ve složce: '{Folder}'. [Uložit]");
        }
    }

    [RelayCommand]
    private async Task OnLoadedAsync()
    {
        // Inicializační logika
        var settings = await Service.LoadSettingsAsync();
        Folder = settings.Folder ?? string.Empty;
        var messFolder = $"Nastavení načtena. Pracovní složka: {Folder}";
        MessSuccess(messFolder);

        var (exception, files) = await FilesService.LoadFilesAsync();

        if (exception != null)
        {
            // Zde můžete přidat logiku pro zobrazení chybové zprávy uživateli
            var mess = $"Chyba při načítání souborů: {exception.Message}";
            Console.WriteLine(mess);
            MessError(mess);
        }
        else
        {
            MessDownload();
        }

        ListViewModel.Entries = [
            ..files.Select(f =>
            {
                var entry = new DiaryEntryViewModel(ListViewModel)
                {
                    FileName = f.FileName,
                    Note = f.Note,
                    MarkdownContent = f.MarkdownContent,
                    Date = f.DateAndTime,
                    IsDirty = false,
                    Trip = f.Trip,
                    WorkDayKind = ListViewModel.WorkKinds.FirstOrDefault(x => x.Value == f.WorkKind?.Value) ,
                    FreeTimeActivity = f.FreeTimeActivity
                };

                entry.Attributes.AssignAtributtes(f.Attributes);
                entry.Tags.AddRange(f.Tags.Select(x => new Tag(x, entry)));
                
                return entry;
            }).OrderByDescending(x => x.Date)
        ];

        ListViewModel.EntrySelected += OnEntrySelected;

        if (ListViewModel.Entries.Any())
        {
            ListViewModel.SelectedEntry = ListViewModel.Entries.First();
        }
        else
        {
            ListViewModel.CreateNewEntryCommand.Execute(null);
        }

        var allTags = new ObservableCollection<Tag>();
        foreach (var entry in ListViewModel.Entries)
        {
            foreach (var tag in entry.Tags)
            {
                if (!allTags.Any(x => x.Value == tag.Value))
                {
                    allTags.Add(tag);
                }
            }
        }
        ListViewModel.SelectedEntry!.Tags = allTags;
    }

    public void MessDownload()
    {
        Messages.Add(new MessageViewModel
        {
            Message = $"Načteno {ListViewModel.Entries.Count} souborů.",
            Timestamp = DateTime.Now,
            Kind = Enums.MessageKind.Download
        });
    }

    [ObservableProperty]
    string _folder = string.Empty;

    partial void OnFolderChanged(string value)
    {
        Folder = value;
    }

    public ObservableCollection<MessageViewModel> Messages { get; } = [];
    [ObservableProperty] MessageViewModel? _lastMessage;

    [RelayCommand]
    private async Task SelectFolderAsync(IStorageProvider? storageProvider)
    {
        if (storageProvider == null) return;

        var folders = await storageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Vyberte pracovní složku",
            AllowMultiple = false
        });

        if (folders.Any())
        {
            Folder = folders[0].TryGetLocalPath() ?? string.Empty;
            try
            {
                await Service.SaveSettingsAsync(new Models.Settings { Folder = Folder });
            }
            catch (Exception ex)
            {
                var messEx = $"Chyba při ukládání nastavení: {ex.Message}";
                MessError(messEx);
                return;
            }

            var mess = $"Pracovní složka nastavena na: {Folder}";
            MessExecuted(mess);
        }
    }

    public void MessExecuted(string mess)
    {
        Messages.Add(new MessageViewModel
        {
            Message = mess,
            Timestamp = DateTime.Now,
            Kind = Enums.MessageKind.Executed
        });
    }

    [RelayCommand]
    async Task SaveAndPublishAsync()
    {
        await SaveFilesAsync();
    }

    async Task SaveFilesAsync()
    {
        var (success, exception) = await FilesService.SaveFilesAsync([.. ListViewModel.Entries.Select(e => new Models.FileData
        {
            FileName = e.FileName,
            MarkdownContent = e.MarkdownContent,
            Note = e.Note,
            DateAndTime = e.Date,
            FreeTimeActivity = e.FreeTimeActivity,
            Attributes = new Attributes().AssignAttributes(e.Attributes),
            Tags = [.. e.Tags.Select(x => x.Value)],
            Trip = e.Trip.HasValue && e.Trip.Value,
            WorkKind = e.WorkDayKind
        })]);

        if (!success && exception != null)
        {
            // Zde můžete přidat logiku pro zobrazení chybové zprávy uživateli
            var mess = $"Chyba při ukládání souborů: {exception.Message}";
            Console.WriteLine(mess);
            MessError(mess);
        }
        else
        {
            MessUploaded();
        }

    }

    public void MessError(string mess)
    {
        Messages.Add(new MessageViewModel
        {
            Message = mess,
            Timestamp = DateTime.Now,
            Kind = Enums.MessageKind.Error
        });
    }

    public void MessSuccess(string mess)
    {
        Messages.Add(new MessageViewModel
        {
            Message = mess,
            Timestamp = DateTime.Now,
            Kind = Enums.MessageKind.Success
        });
    }

    public void MessUploaded()
    {
        Messages.Add(new MessageViewModel
        {
            Message = $"Počet: [{ListViewModel.Entries.Count}] Soubor(y) úspěšně uložen(y) a publikován(y).",
            Timestamp = DateTime.Now,
            Kind = Enums.MessageKind.Upload
        });
    }

    private void OnEntrySelected(DiaryEntryViewModel entry)
    {
        Title = $"{entry.Date:D} -> {entry.FileName}";
        MessSelected(entry);
    }

    public void MessSelected(DiaryEntryViewModel? entry)
    {
        if (entry is not null)
        {
            var mess = $"Záznam vybrán: {entry.Date:D} -> {entry.FileName}";
            var kind = MessageKind.Selected;
            Messages.Add(new MessageViewModel
            {
                Message = mess,
                Timestamp = DateTime.Now,
                Kind = kind
            });
        }
        else
        {
            MessInfo("Přidejte záznam [+]...");
        }
    }

    public void MessInfo(string mess)
    {
        Messages.Add(new MessageViewModel
        {
            Message = $"{mess}",
            Timestamp = DateTime.Now,
            Kind = Enums.MessageKind.Info
        });
    }
}
