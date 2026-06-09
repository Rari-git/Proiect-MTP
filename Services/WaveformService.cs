using System;
using System.Collections.Generic;
using NAudio.Wave;

namespace ResonanceVault.Services;

public class WaveformService
{
    public List<float> GetWaveformPeaks(string filePath, int peakCount)
    {
        var peaks = new List<float>();

        try
        {
            using var reader = new AudioFileReader(filePath);
            var sampleCount = reader.Length / (reader.WaveFormat.BitsPerSample / 8);
            var samplesPerPeak = sampleCount / peakCount;

            if (samplesPerPeak == 0)
            {
                return peaks;
            }

            var buffer = new float[samplesPerPeak];

            for (int i = 0; i < peakCount; i++)
            {
                var samplesRead = reader.Read(buffer, 0, buffer.Length);
                if (samplesRead == 0)
                {
                    break;
                }

                float maxPeak = 0;
                for (int j = 0; j < samplesRead; j++)
                {
                    var absValue = Math.Abs(buffer[j]);
                    if (absValue > maxPeak) maxPeak = absValue;
                }
                peaks.Add(maxPeak);
            }
        }
        catch
        {
            for (int i = 0; i < peakCount; i++) peaks.Add(0f);
        }

        return peaks;
    }
}