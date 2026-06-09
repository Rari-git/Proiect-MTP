using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using NAudio.Wave;
using ResonanceVault.Models;

namespace ResonanceVault.Services;

public class DirectoryScannerService
{
    // Structura ierarhică pentru o clasificare contextuală avansată.
    public static readonly Dictionary<string, Dictionary<string, List<string>>> CategoriiContextuale = new()
    {
        { "Music Production", new() {
            // Prioritizăm loop-urile pentru a le separa de one-shots
            { "Loops", new() { "loop", "break", "pattern", "full", "bpm" } },
            { "Drums", new() { "kick", "snare", "clap", "hat", "cymbal", "perc" } },
            { "Bass", new() { "bass", "808", "sub", "reese" } },
            { "FX", new() { "fx", "impact", "sweep", "noise" } },
            { "Vocals", new() { "vocal", "vox", "chant" } }
        }},
        { "Game Dev", new() {
            { "Combat", new() { "hit", "sword", "gun", "explosion" } },
            { "Movement", new() { "jump", "run", "step", "footstep", "land" } },
            { "Items", new() { "pickup", "coin", "powerup", "chest" } },
            { "Environment", new() { "wind", "rain", "cave", "fire", "nature", "ambient" } }
        }},
        { "App/UI Dev", new() {
            { "Interactions", new() { "click", "hover", "tap", "swipe", "ui_" } },
            { "Notifications", new() { "success", "error", "alert", "notification", "ding" } },
            { "System", new() { "startup", "shutdown", "load", "refresh", "keyboard", "system" } }
        }}
    };

    public DirectoryScannerService()
    {
        // Constructorul este acum gol, deoarece logica este centralizată în dicționarul static.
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

        // Iterăm prin noua structură ierarhică pentru a găsi prima potrivire.
        // Ordinea din dicționar contează (ex: "Loops" este verificat înainte de "Drums").
        foreach (var mainContext in CategoriiContextuale.Values)
        {
            foreach (var subCategory in mainContext)
            {
                if (subCategory.Value.Any(keyword => normalizedName.Contains(keyword)))
                {
                    return subCategory.Key; // Returnează numele sub-categoriei, ex: "Drums", "Combat"
                }
            }
        }

        // Dacă nu se găsește nicio potrivire, fișierul este neclasificat.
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