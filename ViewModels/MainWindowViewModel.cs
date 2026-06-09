using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ResonanceVault.Models;
using ResonanceVault.Services;

namespace ResonanceVault.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly List<AudioSample> _allScannedSamples;
    private readonly DirectoryScannerService _scannerService;
    private readonly AudioPlaybackService _playbackService;

    [ObservableProperty]
    private ObservableCollection<AudioSample> _displayedSamples;

    [ObservableProperty]
    private ObservableCollection<string> _availableCategories;

    [ObservableProperty]
    private string _targetDirectoryPath;

    [ObservableProperty]
    private string _searchQuery;

    [ObservableProperty]
    private string _selectedCategoryFilter;

    [ObservableProperty]
    private AudioSample _selectedSample;

    public MainWindowViewModel()
    {
        _allScannedSamples = new List<AudioSample>();
        _displayedSamples = new ObservableCollection<AudioSample>();
        _availableCategories = new ObservableCollection<string> 
        { 
            "Toate", "Kick", "Snare / Clap", "Hi-Hat", "Bass", "Drum Loop", "Atmosphere", "FX", "Vocal", "Uncategorized" 
        };
        _scannerService = new DirectoryScannerService();
        _playbackService = new AudioPlaybackService();
        _targetDirectoryPath = @"C:\";
        _searchQuery = string.Empty;
        _selectedCategoryFilter = "Toate";
    }

    [RelayCommand]
    private void ScanDirectory()
    {
        _allScannedSamples.Clear();
        DisplayedSamples.Clear();
        
        var scannedFiles = _scannerService.ScanDirectory(TargetDirectoryPath);
        
        foreach (var file in scannedFiles)
        {
            _allScannedSamples.Add(file);
            DisplayedSamples.Add(file);
        }
    }

    partial void OnSearchQueryChanged(string value)
    {
        ApplyFilters();
    }

    partial void OnSelectedCategoryFilterChanged(string value)
    {
        ApplyFilters();
    }

    partial void OnSelectedSampleChanged(AudioSample value)
    {
        if (value != null)
        {
            _playbackService.PlayFile(value.FullFilePath);
        }
    }

    private void ApplyFilters()
    {
        DisplayedSamples.Clear();

        var filteredList = _allScannedSamples.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            filteredList = filteredList.Where(sample => 
                sample.FileName.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(SelectedCategoryFilter) && SelectedCategoryFilter != "Toate")
        {
            filteredList = filteredList.Where(sample => sample.Category == SelectedCategoryFilter);
        }

        foreach (var sample in filteredList)
        {
            DisplayedSamples.Add(sample);
        }
    }
}