using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;

namespace ResonanceVault.Models;

public partial class AudioSample : ObservableObject
{
    public string FileName { get; set; }
    public string FullFilePath { get; set; }
    public string Category { get; set; }
    public string FormattedDuration { get; set; }

    [ObservableProperty]
    private List<float>? _waveformPeaks;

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
        FileName = fileName;
        FullFilePath = fullFilePath;
        Category = "Uncategorized";
        FormattedDuration = "00:00";
        _isFavorite = false;
        _waveformPeaks = null;
    }
}