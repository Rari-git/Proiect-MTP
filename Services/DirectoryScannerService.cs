using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using NAudio.Wave;
using ResonanceVault.Models;

namespace ResonanceVault.Services;

public class DirectoryScannerService
{
    private readonly Dictionary<string, List<string>> _categoryKeywords;
    private readonly List<string> _loopOrBreakKeywords;

    public DirectoryScannerService()
    {
        // Cuvinte cheie care indică un loop sau un break și care au prioritate.
        _loopOrBreakKeywords = new List<string>
        {
            "loop", "bpm", "break", "pattern", "full"
        };

        // Cuvinte cheie pentru sample-uri one-shot și alte categorii.
        _categoryKeywords = new Dictionary<string, List<string>>
        {
            { "Kick", new List<string> { "kick" } },
            { "Snare / Clap", new List<string> { "snare", "clap" } },
            { "Hi-Hat", new List<string> { "hat", "cymbal" } },
            { "Bass", new List<string> { "bass", "808", "reese" } },
            { "Atmosphere", new List<string> { "pad", "atmos" } },
            { "FX", new List<string> { "fx", "sweep", "impact" } },
            { "Vocal", new List<string> { "vocal", "vox" } }
        };
    }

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

        // 1. Prioritizează loop-urile și break-urile. Dacă numele fișierului conține unul dintre aceste cuvinte, este 'Drum Loop'.
        if (_loopOrBreakKeywords.Any(keyword => normalizedName.Contains(keyword)))
        {
            return "Drum Loop";
        }

        // 2. Dacă nu este un loop, verifică celelalte categorii.
        foreach (var categoryPair in _categoryKeywords)
        {
            if (categoryPair.Value.Any(keyword => normalizedName.Contains(keyword)))
            {
                return categoryPair.Key;
            }
        }

        // 3. Dacă nu se găsește nicio categorie, este neclasificat.
        return "Uncategorized";
    }

    private string GetAudioDuration(string filePath)
    {
        try
        {
            using var reader = new AudioFileReader(filePath);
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