using Avalonia.Controls;
using CommunityToolkit.Mvvm.Messaging;
using DiaryApp.Messages;

namespace DiaryApp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        WeakReferenceMessenger.Default.Register<MinimalizeMessage>(this, (_, _) =>
        {
            WindowState = WindowState.Minimized;
        });
    }
}