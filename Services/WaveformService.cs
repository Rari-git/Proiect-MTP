using System;
using System.Collections.Generic;
using NAudio.Wave;
using System.Linq;

namespace ResonanceVault.Services;

public class WaveformService
{
    public List<float> GetWaveformPeaks(string filePath, int samplesCount = 50)
    {
        var peaks = new List<float>();
        try
        {
            using var reader = new AudioFileReader(filePath);
            int samplesPerPeak = (int)(reader.Length / (reader.WaveFormat.BlockAlign * samplesCount));
            float[] buffer = new float[samplesPerPeak > 0 ? samplesPerPeak : 1];
            
            while (reader.Read(buffer, 0, buffer.Length) > 0)
            {
                peaks.Add(buffer.Select(Math.Abs).Max());
            }
        }
        catch {}
        return peaks;
    }
}