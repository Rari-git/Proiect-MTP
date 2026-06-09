using System;

namespace ResonanceVault.Models;

public class AudioSample
{
    public string FileName { get; set; }
    public string FullFilePath { get; set; }
    public TimeSpan Duration { get; set; }
    public int BeatsPerMinute { get; set; }
    public string Category { get; set; }
    public bool IsMarkedAsFavorite { get; set; }

    public AudioSample(string fileName, string fullFilePath)
    {
        FileName = fileName;
        FullFilePath = fullFilePath;
        Category = string.Empty;
    }

    public void MarkAsFavorite()
    {
        IsMarkedAsFavorite = true;
    }

    public void RemoveFromFavorites()
    {
        IsMarkedAsFavorite = false;
    }
}