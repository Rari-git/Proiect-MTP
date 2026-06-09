using CommunityToolkit.Mvvm.ComponentModel;

namespace ResonanceVault.Models;

public partial class AudioSample : ObservableObject
{
    public string FileName { get; set; }
    public string FullFilePath { get; set; }
    public string Category { get; set; }
    public string FormattedDuration { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StarIcon))]
    private bool _isFavorite;

    public string StarIcon => IsFavorite ? "⭐" : "☆";

    public AudioSample(string fileName, string fullFilePath)
    {
        FileName = fileName;
        FullFilePath = fullFilePath;
        Category = "Uncategorized";
        FormattedDuration = "00:00";
        _isFavorite = false;
    }
}