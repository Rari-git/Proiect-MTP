using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using ResonanceVault.ViewModels;
using System.Linq;

namespace ResonanceVault.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void OnBrowseFolderClicked(object sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null)
        {
            return;
        }

        var folderPickerOptions = new FolderPickerOpenOptions
        {
            Title = "Alege folderul cu sample-uri",
            AllowMultiple = false
        };

        var selectedFolders = await topLevel.StorageProvider.OpenFolderPickerAsync(folderPickerOptions);

        if (selectedFolders != null && selectedFolders.Any())
        {
            var localFolderPath = selectedFolders[0].TryGetLocalPath();
            
            if (localFolderPath != null && DataContext is MainWindowViewModel viewModel)
            {
                viewModel.TargetDirectoryPath = localFolderPath;
            }
        }
    }
}