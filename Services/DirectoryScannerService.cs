using System;
using System.Collections.Generic;
using System.IO;
using NAudio.Wave;
using ResonanceVault.Models;

namespace ResonanceVault.Services;

public class DirectoryScannerService
{
    public List<AudioSample> ScanDirectory(string targetDirectory)
    {
        var discoveredSamples = new List<AudioSample>();

        if (!Directory.Exists(targetDirectory))
        {
            return discoveredSamples;
        }

        var audioFiles = Directory.GetFiles(targetDirectory, "*.*", SearchOption.AllDirectories);
        var waveformService = new WaveformService();

        foreach (var filePath in audioFiles)
        {
            if (filePath.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) ||
                filePath.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
            {
                var fileName = Path.GetFileName(filePath);
                var newSample = new AudioSample(fileName, filePath);

                newSample.Category = DetermineAudioCategory(fileName);
                newSample.FormattedDuration = GetAudioDuration(filePath);
                newSample.WaveformPeaks = waveformService.GetWaveformPeaks(filePath, 50);

                discoveredSamples.Add(newSample);
            }
        }

        return discoveredSamples;
    }

    private string DetermineAudioCategory(string fileName)
    {
        var normalizedName = fileName.ToLowerInvariant();

        if (normalizedName.Contains("kick")) return "Kick";
        if (normalizedName.Contains("snare") || normalizedName.Contains("clap")) return "Snare / Clap";
        if (normalizedName.Contains("hat") || normalizedName.Contains("cymbal")) return "Hi-Hat";
        if (normalizedName.Contains("bass") || normalizedName.Contains("808") || normalizedName.Contains("reese")) return "Bass";
        if (normalizedName.Contains("break") || normalizedName.Contains("loop")) return "Drum Loop";
        if (normalizedName.Contains("pad") || normalizedName.Contains("atmos")) return "Atmosphere";
        if (normalizedName.Contains("fx") || normalizedName.Contains("sweep") || normalizedName.Contains("impact")) return "FX";
        if (normalizedName.Contains("vocal") || normalizedName.Contains("vox")) return "Vocal";

        return "Uncategorized";
    }

    private string GetAudioDuration(string filePath)
    {
        try
        {
            using var reader = new NAudio.Wave.AudioFileReader(filePath);
            var time = reader.TotalTime;

            if (time.TotalSeconds < 1)
            {
                return $"{time.TotalMilliseconds:F0} ms";
            }

            if (time.TotalMinutes < 1)
            {
                return $"{time.TotalSeconds:F2} s";
            }

            return time.ToString(@"mm\:ss");
        }
        catch
        {
            return "N/A";
        }
    }
}