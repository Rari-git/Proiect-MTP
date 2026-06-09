using System;
using System.Collections.Generic;
using System.Linq;
using NAudio.Wave;

namespace ResonanceVault.Services;

public class WaveformService
{
    public List<float> GetWaveformPeaks(string filePath, int peakCount)
    {
        // Valoare minimă pentru a preveni 'găurile' vizuale în UI pentru fișiere tăcute.
        const float silentThreshold = 0.001f;
        const float visualFloor = 0.1f;

        try
        {
            using var reader = new AudioFileReader(filePath);
            
            // Numărul total de sample-uri (valori float) din fișier.
            var totalSampleCount = reader.Length / (reader.WaveFormat.BitsPerSample / 8);
            if (totalSampleCount == 0)
            {
                return Enumerable.Repeat(visualFloor, peakCount).ToList();
            }

            var samplesPerPeak = (int)(totalSampleCount / peakCount);
            if (samplesPerPeak < 1)
            {
                // Pentru fișiere foarte scurte, nu putem genera numărul de peak-uri cerut.
                // Returnăm o reprezentare vizuală minimă.
                return Enumerable.Repeat(visualFloor, peakCount).ToList();
            }

            var hybridValues = new List<float>(peakCount);
            float globalMaxHybridValue = 0f;

            var buffer = new float[samplesPerPeak];

            // Prima trecere: Calculăm valorile hibride (RMS + Peak) și găsim maximul global.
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
                
                // Algoritm hibrid: combinăm energia medie (RMS) cu vârful tranzient (Peak).
                float hybridValue = (rms * 0.7f) + (maxPeakInChunk * 0.3f);
                hybridValues.Add(hybridValue);

                if (hybridValue > globalMaxHybridValue)
                {
                    globalMaxHybridValue = hybridValue;
                }
            }

            // Dacă fișierul este tăcut, prevenim o linie dreaptă.
            if (globalMaxHybridValue < silentThreshold)
            {
                return Enumerable.Repeat(visualFloor, hybridValues.Count).ToList();
            }

            var finalPeaks = new List<float>(hybridValues.Count);

            // A doua trecere: Normalizăm, convertim în dB și mapăm la scara vizuală (logaritmic).
            const float minDb = -60.0f; // Intervalul dinamic vizual. -60dB este un standard bun.

            foreach (var value in hybridValues)
            {
                // 1. Normalizare Auto-Gain: fiecare valoare este raportată la maximul din fișier.
                float normalized = value / globalMaxHybridValue;

                // 2. Convertim la decibeli. Adăugăm un epsilon mic pentru a evita log(0).
                float db = 20.0f * (float)Math.Log10(normalized + 1e-7f);

                // 3. Mapăm valoarea dB din intervalul [minDb, 0] la intervalul vizual [0.0, 1.0].
                // Orice valoare sub minDb va fi 0, iar 0dB va fi 1.0.
                float scaled = (db - minDb) / -minDb;

                // 4. Clamp: ne asigurăm că valoarea rămâne strict în intervalul [0, 1].
                float clamped = Math.Max(0.0f, Math.Min(1.0f, scaled));

                finalPeaks.Add(clamped);
            }

            return finalPeaks;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating waveform for {filePath}: {ex.Message}");
            // În caz de eroare, returnăm o vizualizare minimă pentru a nu avea 'găuri' în UI.
            return Enumerable.Repeat(visualFloor, peakCount).ToList();
        }
    }
}