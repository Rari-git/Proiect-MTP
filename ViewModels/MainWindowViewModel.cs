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
    private readonly AppConfigService _configService;
    private AppConfig _currentConfig;

    [ObservableProperty]
    private ObservableCollection<AudioSample> _displayedSamples;

    [ObservableProperty]
    private ObservableCollection<string> _availableCategories;

    [ObservableProperty]
    private ObservableCollection<AudioDevice> _availableAudioDevices;

    [ObservableProperty]
    private string _targetDirectoryPath;

    [ObservableProperty]
    private string _searchQuery;

    [ObservableProperty]
    private string _selectedCategoryFilter;

    [ObservableProperty]
    private AudioSample? _selectedSample;

    [ObservableProperty]
    private AudioDevice? _selectedAudioDevice;

    [ObservableProperty]
    private double _playbackVolume;

    [ObservableProperty]
    private bool _showOnlyFavorites;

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
        _configService = new AppConfigService();
        _currentConfig = _configService.LoadConfig();
        
        _availableAudioDevices = new ObservableCollection<AudioDevice>(_playbackService.GetAvailableDevices());
        if (_availableAudioDevices.Any())
        {
            SelectedAudioDevice = _availableAudioDevices.First();
        }

        _playbackVolume = 0.7;
        _targetDirectoryPath = string.Empty;
        _searchQuery = string.Empty;
        _selectedCategoryFilter = "Toate";
        _showOnlyFavorites = false;

        LoadSavedDirectories();
    }

    private void LoadSavedDirectories()
    {
        foreach (var directory in _currentConfig.ScannedDirectories)
        {
            ProcessDirectoryFiles(directory);
        }
        ApplyFilters();
    }

    [RelayCommand]
    private void ScanDirectory()
    {
        if (string.IsNullOrWhiteSpace(TargetDirectoryPath)) return;

        _currentConfig.ScannedDirectories.Add(TargetDirectoryPath);
        _configService.SaveConfig(_currentConfig);
        
        ProcessDirectoryFiles(TargetDirectoryPath);
        ApplyFilters();
        
        TargetDirectoryPath = string.Empty;
    }

    private void ProcessDirectoryFiles(string directoryPath)
    {
        var scannedFiles = _scannerService.ScanDirectory(directoryPath);
        
        foreach (var file in scannedFiles)
        {
            if (_allScannedSamples.Any(s => s.FullFilePath == file.FullFilePath))
            {
                continue;
            }

            if (_currentConfig.FavoritePaths.Contains(file.FullFilePath))
            {
                file.IsFavorite = true;
            }
            
            _allScannedSamples.Add(file);
        }
    }

    [RelayCommand]
    private void PlaySelectedAudio()
    {
        if (SelectedSample != null)
        {
            PlayAudio(SelectedSample);
        }
    }

    [RelayCommand]
    private void PlayAudio(AudioSample sample)
    {
        if (sample != null && SelectedAudioDevice != null)
        {
            _playbackService.PlayFile(sample.FullFilePath, SelectedAudioDevice.DeviceNumber, (float)PlaybackVolume);
        }
    }

    [RelayCommand]
    private void ToggleFavorite(AudioSample sample)
    {
        if (sample == null) return;

        sample.IsFavorite = !sample.IsFavorite;
        
        if (sample.IsFavorite)
        {
            _currentConfig.FavoritePaths.Add(sample.FullFilePath);
        }
        else
        {
            _currentConfig.FavoritePaths.Remove(sample.FullFilePath);
        }

        _configService.SaveConfig(_currentConfig);

        if (ShowOnlyFavorites)
        {
            ApplyFilters();
        }
    }

    partial void OnPlaybackVolumeChanged(double value) => _playbackService.SetVolume((float)value);
    partial void OnSearchQueryChanged(string value) => ApplyFilters();
    partial void OnSelectedCategoryFilterChanged(string value) => ApplyFilters();
    partial void OnShowOnlyFavoritesChanged(bool value) => ApplyFilters();

    private void ApplyFilters()
    {
        DisplayedSamples.Clear();

        var filteredList = _allScannedSamples.AsEnumerable();

        if (ShowOnlyFavorites)
        {
            filteredList = filteredList.Where(sample => sample.IsFavorite);
        }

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