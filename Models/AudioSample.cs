using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;

namespace ResonanceVault.Models;

public partial class AudioSample : ObservableObject
{
    [ObservableProperty]
    private string _fileName;

    [ObservableProperty]
    private string _fullFilePath;

    [ObservableProperty]
    private string _category;

    [ObservableProperty]
    private string _formattedDuration;

    [ObservableProperty]
    private List<float>? _waveformPeaks;

    [ObservableProperty]
    private bool _isRenaming;

    [ObservableProperty]
    private string _editableName;

    [ObservableProperty]
    private int _bpm;

    [ObservableProperty]
    private string _key;

    [ObservableProperty]
    private bool _isSelected;

    private bool _isFavorite;
    public bool IsFavorite
    {
        get => _isFavorite;
        set
        {
            SetProperty(ref _isFavorite, value);
            OnPropertyChanged(nameof(StarIcon));
        }
    }

    public string StarIcon => IsFavorite ? "⭐" : "☆";

    public AudioSample(string fileName, string fullFilePath)
    {
        _fileName = fileName;
        _fullFilePath = fullFilePath;
        _category = "Uncategorized";
        _formattedDuration = "00:00";
        _isFavorite = false;
        _waveformPeaks = null;
        _editableName = string.Empty;
        _key = string.Empty;
    }
}
