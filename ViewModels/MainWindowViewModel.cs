﻿using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ResonanceVault.Models;
using ResonanceVault.Services;
using Avalonia.Threading;

namespace ResonanceVault.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly List<AudioSample> _allScannedSamples;
    private readonly Dictionary<string, string> _categoryToContextMap;
    private readonly DirectoryScannerService _scannerService;
    private readonly AudioPlaybackService _playbackService;
    private readonly AppConfigService _configService;
    private readonly AnalysisService _analysisService;
    private readonly ExportService _exportService;
    private AppConfig _currentConfig;
    private AudioSample? _currentlyPlayingSample;
    private bool _isPlaying;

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

    [ObservableProperty]
    private string _exportDestinationPath;

    [ObservableProperty]
    private string _exportPrefix;

    [ObservableProperty]
    private string? _searchBpm;

    [ObservableProperty]
    private string? _searchKey;

    [ObservableProperty]
    private double _bpmTolerance = 5.0;

    [ObservableProperty]
    private bool _isExportOverlayVisible;

    [ObservableProperty]
    private bool _isAllSelected;

    [ObservableProperty]
    private bool _filterGroupMusic = true;

    [ObservableProperty]
    private bool _filterGroupGameDev = true;

    [ObservableProperty]
    private bool _filterGroupAppDev = true;

    partial void OnFilterGroupMusicChanged(bool value) => UpdateAvailableCategories();
    partial void OnFilterGroupGameDevChanged(bool value) => UpdateAvailableCategories();
    partial void OnFilterGroupAppDevChanged(bool value) => UpdateAvailableCategories();

    partial void OnIsAllSelectedChanged(bool value)
    {
        foreach (var sample in DisplayedSamples)
        {
            sample.IsSelected = value;
        }
    }

    public MainWindowViewModel()
    {
        _allScannedSamples = new List<AudioSample>();
        _displayedSamples = new ObservableCollection<AudioSample>();
        _availableCategories = new ObservableCollection<string>();

        _categoryToContextMap = new Dictionary<string, string>();
        foreach (var mainContext in DirectoryScannerService.CategoriiContextuale)
        {
            foreach (var subCategoryKey in mainContext.Value.Keys)
            {
                _categoryToContextMap[subCategoryKey] = mainContext.Key;
            }
        }

        _scannerService = new DirectoryScannerService();
        _playbackService = new AudioPlaybackService();
        _playbackService.PlaybackStopped += (s, e) =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                _isPlaying = false;
                if (_currentlyPlayingSample != null)
                {
                    _currentlyPlayingSample.IsPlaying = false;
                }
            });
        };
        _configService = new AppConfigService();
        _analysisService = new AnalysisService();
        _exportService = new ExportService();
        _currentConfig = _configService.LoadConfig();

        _availableAudioDevices = new ObservableCollection<AudioDevice>(_playbackService.GetAvailableDevices());
        if (_availableAudioDevices.Any())
        {
            SelectedAudioDevice = _availableAudioDevices.First();
        }

        _playbackVolume = 0.7;
        _targetDirectoryPath = string.Empty;
        _showOnlyFavorites = false;
        _exportDestinationPath = string.Empty;
        _exportPrefix = string.Empty;
        _searchQuery = string.Empty;
        _selectedCategoryFilter = "Toate";

        UpdateAvailableCategories();
        LoadSavedDirectories();
    }

    private void UpdateAvailableCategories()
    {
        var currentSelection = SelectedCategoryFilter;

        AvailableCategories.Clear();
        AvailableCategories.Add("Toate");

        if (FilterGroupMusic)
        {
            foreach (var subCategory in DirectoryScannerService.CategoriiContextuale["Music Production"].Keys)
            {
                AvailableCategories.Add(subCategory);
            }
        }
        if (FilterGroupGameDev)
        {
            foreach (var subCategory in DirectoryScannerService.CategoriiContextuale["Game Dev"].Keys)
            {
                AvailableCategories.Add(subCategory);
            }
        }
        if (FilterGroupAppDev)
        {
            foreach (var subCategory in DirectoryScannerService.CategoriiContextuale["App/UI Dev"].Keys)
            {
                AvailableCategories.Add(subCategory);
            }
        }

        AvailableCategories.Add("Uncategorized");

        SelectedCategoryFilter = (!string.IsNullOrEmpty(currentSelection) && AvailableCategories.Contains(currentSelection))
                                 ? currentSelection
                                 : "Toate";

        ApplyFilters();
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

            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                bool shouldCalculateBpm = file.Category == "Loops";

                var (bpm, key) = await _analysisService.AnalyzeAudioAsync(file.FullFilePath, shouldCalculateBpm);

                Dispatcher.UIThread.Post(() =>
                {
                    file.Bpm = bpm;
                    file.Key = key;
                });
            });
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
            if (_currentlyPlayingSample == sample && _isPlaying)
            {
                _playbackService.Stop();
                _isPlaying = false;
                sample.IsPlaying = false;
            }
            else
            {
                if (_currentlyPlayingSample != null)
                {
                    _currentlyPlayingSample.IsPlaying = false;
                }

                _playbackService.PlayFile(sample.FullFilePath, SelectedAudioDevice.DeviceNumber, (float)PlaybackVolume);
                _currentlyPlayingSample = sample;
                _isPlaying = true;
                sample.IsPlaying = true;
            }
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

    [RelayCommand]
    private void StartRename(AudioSample sample)
    {
        if (sample == null) return;
        sample.EditableName = System.IO.Path.GetFileNameWithoutExtension(sample.FileName);
        sample.IsRenaming = true;
    }

    [RelayCommand]
    private void ConfirmRename(AudioSample sample)
    {
        if (sample == null) return;

        if (string.IsNullOrWhiteSpace(sample.EditableName) ||
            sample.EditableName == System.IO.Path.GetFileNameWithoutExtension(sample.FileName))
        {
            sample.IsRenaming = false;
            return;
        }

        try
        {
            var directory = System.IO.Path.GetDirectoryName(sample.FullFilePath);
            var extension = System.IO.Path.GetExtension(sample.FileName);
            var newFileName = sample.EditableName + extension;

            if (directory != null)
            {
                var newFilePath = System.IO.Path.Combine(directory, newFileName);

                if (!System.IO.File.Exists(newFilePath))
                {
                    System.IO.File.Move(sample.FullFilePath, newFilePath);

                    sample.FileName = newFileName;
                    sample.FullFilePath = newFilePath;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error renaming file: " + ex.Message);
        }
        finally
        {
            sample.IsRenaming = false;
        }
    }

    [RelayCommand]
    private void CancelRename(AudioSample sample)
    {
        if (sample == null) return;
        sample.IsRenaming = false;
    }

    [RelayCommand]
    private void OpenExportOverlay()
    {
        if (_allScannedSamples.Any(s => s.IsSelected))
        {
            IsExportOverlayVisible = true;
        }
    }

    [RelayCommand]
    private void CancelExport()
    {
        IsExportOverlayVisible = false;
    }

    [RelayCommand]
    private async System.Threading.Tasks.Task ConfirmExportAsync()
    {
        if (string.IsNullOrWhiteSpace(ExportDestinationPath))
        {
            return;
        }

        var selectedSamples = _allScannedSamples.Where(s => s.IsSelected).ToList();
        if (selectedSamples.Any())
        {
            await _exportService.ExportFilesAsync(selectedSamples, ExportDestinationPath, ExportPrefix);
        }

        foreach (var sample in selectedSamples)
        {
            sample.IsSelected = false;
        }

        IsExportOverlayVisible = false;
    }

    [RelayCommand]
    private void RemoveSample(AudioSample sample)
    {
        if (sample == null) return;

        if (_allScannedSamples.Contains(sample))
        {
            _allScannedSamples.Remove(sample);
        }

        if (DisplayedSamples.Contains(sample))
        {
            DisplayedSamples.Remove(sample);
        }
    }

    [RelayCommand]
    private void ClearAllSamples()
    {
        _allScannedSamples.Clear();
        DisplayedSamples.Clear();
        _currentConfig.ScannedDirectories.Clear();
        _configService.SaveConfig(_currentConfig);
    }

    partial void OnPlaybackVolumeChanged(double value) => _playbackService.SetVolume((float)value);
    partial void OnSearchQueryChanged(string value) => ApplyFilters();
    partial void OnSelectedCategoryFilterChanged(string value) => ApplyFilters();
    partial void OnShowOnlyFavoritesChanged(bool value) => ApplyFilters();
    partial void OnSearchBpmChanged(string? value) => ApplyFilters();
    partial void OnSearchKeyChanged(string? value) => ApplyFilters();
    partial void OnBpmToleranceChanged(double value) => ApplyFilters();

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
                sample.FileName.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(SelectedCategoryFilter) && SelectedCategoryFilter != "Toate")
        {
            filteredList = filteredList.Where(sample => sample.Category == SelectedCategoryFilter);
        }
        else
        {
            var anyContextSelected = FilterGroupMusic || FilterGroupGameDev || FilterGroupAppDev;

            if (anyContextSelected)
            {
                filteredList = filteredList.Where(sample =>
                {
                    if (sample.Category == "Uncategorized") return true;

                    if (_categoryToContextMap.TryGetValue(sample.Category, out var mainContext))
                    {
                        if (FilterGroupMusic && mainContext == "Music Production") return true;
                        if (FilterGroupGameDev && mainContext == "Game Dev") return true;
                        if (FilterGroupAppDev && mainContext == "App/UI Dev") return true;
                    }
                    return false;
                });
            }
        }

        if (!string.IsNullOrWhiteSpace(SearchBpm) && int.TryParse(SearchBpm, out int targetBpm))
        {
            filteredList = filteredList.Where(sample => sample.Bpm > 0 && Math.Abs(sample.Bpm - targetBpm) <= BpmTolerance);
        }

        if (!string.IsNullOrWhiteSpace(SearchKey))
        {
            var searchKeyClean = SearchKey.Trim();
            filteredList = filteredList.Where(sample => !string.IsNullOrEmpty(sample.Key) && sample.Key.Contains(searchKeyClean, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var sample in filteredList)
        {
            DisplayedSamples.Add(sample);
        }
    }
}