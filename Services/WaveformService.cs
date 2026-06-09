using System;
using System.Collections.Generic;
using System.Linq;
using NAudio.Wave;

namespace ResonanceVault.Services;

public class WaveformService
{
    public List<float> GetWaveformPeaks(string filePath, int peakCount)
    {
        const float silentThreshold = 0.001f;
        const float visualFloor = 0.1f;

        try
        {
            using var reader = new AudioFileReader(filePath);

            var totalSampleCount = reader.Length / (reader.WaveFormat.BitsPerSample / 8);
            if (totalSampleCount == 0)
            {
                return Enumerable.Repeat(visualFloor, peakCount).ToList();
            }

            var samplesPerPeak = (int)(totalSampleCount / peakCount);
            if (samplesPerPeak < 1)
            {
                return Enumerable.Repeat(visualFloor, peakCount).ToList();
            }

            var hybridValues = new List<float>(peakCount);
            float globalMaxHybridValue = 0f;

            var buffer = new float[samplesPerPeak];

            for (int i = 0; i < peakCount; i++)
            {
                var samplesRead = reader.Read(buffer, 0, buffer.Length);
                if (samplesRead == 0) break;

                double sumOfSquares = 0;
                float maxPeakInChunk = 0f;

                for (int j = 0; j < samplesRead; j++)
                {
                    var sampleValue = buffer[j];
                    var absValue = Math.Abs(sampleValue);

                    if (absValue > maxPeakInChunk)
                    {
                        maxPeakInChunk = absValue;
                    }
                    sumOfSquares += (double)sampleValue * sampleValue;
                }

                float rms = (float)Math.Sqrt(sumOfSquares / samplesRead);

                float hybridValue = (rms * 0.7f) + (maxPeakInChunk * 0.3f);
                hybridValues.Add(hybridValue);

                if (hybridValue > globalMaxHybridValue)
                {
                    globalMaxHybridValue = hybridValue;
                }
            }

            if (globalMaxHybridValue < silentThreshold)
            {
                return Enumerable.Repeat(visualFloor, hybridValues.Count).ToList();
            }

            var finalPeaks = new List<float>(hybridValues.Count);

            const float minDb = -60.0f;

            foreach (var value in hybridValues)
            {
                float normalized = value / globalMaxHybridValue;

                float db = 20.0f * (float)Math.Log10(normalized + 1e-7f);

                float scaled = (db - minDb) / -minDb;

                float clamped = Math.Max(0.0f, Math.Min(1.0f, scaled));

                finalPeaks.Add(clamped);
            }

            return finalPeaks;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating waveform for {filePath}: {ex.Message}");
            return Enumerable.Repeat(visualFloor, peakCount).ToList();
        }
    }
}