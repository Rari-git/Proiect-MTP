using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using ResonanceVault.Models;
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

    private async void OnBrowseExportFolderClicked(object sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null)
        {
            return;
        }

        var folderPickerOptions = new FolderPickerOpenOptions
        {
            Title = "Alege folderul de export",
            AllowMultiple = false
        };

        var selectedFolders = await topLevel.StorageProvider.OpenFolderPickerAsync(folderPickerOptions);

        if (selectedFolders != null && selectedFolders.Any())
        {
            var localFolderPath = selectedFolders[0].TryGetLocalPath();

            if (localFolderPath != null && DataContext is MainWindowViewModel viewModel)
            {
                viewModel.ExportDestinationPath = localFolderPath;
            }
        }
    }

    private async void OnSamplePointerPressed(object sender, PointerPressedEventArgs e)
    {
        var control = sender as Control;
        var sample = control?.DataContext as AudioSample;

        if (sample == null || string.IsNullOrEmpty(sample.FullFilePath))
        {
            return;
        }

        var topLevel = TopLevel.GetTopLevel(control);
        if (topLevel == null)
        {
            return;
        }

        var fileItem = await topLevel.StorageProvider.TryGetFileFromPathAsync(sample.FullFilePath);
        if (fileItem == null)
        {
            return;
        }

        var dragData = new DataTransfer();
        var item = DataTransferItem.CreateFile(fileItem);
        dragData.Add(item);

        await DragDrop.DoDragDropAsync(e, dragData, DragDropEffects.Copy);
    }
}