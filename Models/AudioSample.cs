namespace ResonanceVault.Models;

public class AudioSample
{
    public string FileName { get; set; }
    public string FullFilePath { get; set; }
    public string Category { get; set; }
    public string FormattedDuration { get; set; }

    public AudioSample(string fileName, string fullFilePath)
    {
        FileName = fileName;
        FullFilePath = fullFilePath;
        Category = "Uncategorized";
        FormattedDuration = "00:00";
    }
}