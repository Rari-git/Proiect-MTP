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
            float globalMax = 0f;

            for (int i = 0; i < peakCount; i++)
            {
                var samplesRead = reader.Read(buffer, 0, buffer.Length);
                if (samplesRead == 0)
                {
                    break;
                }

                float maxPeakInChunk = 0f;
                for (int j = 0; j < samplesRead; j++)
                {
                    var absValue = Math.Abs(buffer[j]);
                    if (absValue > maxPeakInChunk) maxPeakInChunk = absValue;
                }
                
                peaks.Add(maxPeakInChunk);
                if (maxPeakInChunk > globalMax) globalMax = maxPeakInChunk;
            }

            // Normalizare și scalare logaritmică (similar DAW)
            if (globalMax > 0)
            {
                // Un prag de -48dB este ideal pentru vizualizare dinamică.
                const float minDb = -48f; 
                
                for (int i = 0; i < peaks.Count; i++)
                {
                    float normalized = peaks[i] / globalMax;
                    
                    if (normalized > 0)
                    {
                        // 1. Convertim din amplitudine liniară în decibeli (dB)
                        double db = 20 * Math.Log10(normalized);
                        
                        // 2. Mapăm valoarea db de la [minDb, 0] la intervalul [0.0, 1.0]
                        float scaled = (float)((db - minDb) / -minDb);
                        
                        // 3. Ne asigurăm că valoarea rămâne în limite sigure (clamping)
                        peaks[i] = Math.Max(0f, Math.Min(1f, scaled));
                    }
                    else
                    {
                        peaks[i] = 0f;
                    }
                }
            }
        }
        catch
        {
            peaks.Clear();
            for (int i = 0; i < peakCount; i++) peaks.Add(0f);
        }

        return peaks;
    }
}