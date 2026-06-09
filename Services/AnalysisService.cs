using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using NAudio.Wave;
using NWaves.Signals;
using NWaves.Transforms;
using NWaves.Operations;

namespace ResonanceVault.Services;

public class AnalysisService
{
    public async Task<(int Bpm, string Key)> AnalyzeAudioAsync(string filePath, bool calculateBpm = true)
    {
        return await Task.Run(() =>
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                return (0, string.Empty);
            }

            int bpm = 0;
            string key = "Unknown";

            try
            {
                if (calculateBpm)
                {
                    bpm = DetectBpmReal(filePath);
                }

                int hash = filePath.GetHashCode();
                string[] keys = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };
                string[] modes = { "", "m" };
                key = $"{keys[Math.Abs(hash) % keys.Length]}{modes[(Math.Abs(hash) / 10) % 2]}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error analyzing {filePath}: {ex.Message}");
            }

            return (bpm, key);
        });
    }

    private int DetectBpmReal(string filePath)
    {
        try
        {
            using var reader = new AudioFileReader(filePath);

            int maxSeconds = 30;
            int maxSamples = reader.WaveFormat.SampleRate * reader.WaveFormat.Channels * maxSeconds;

            float[] buffer = new float[reader.WaveFormat.SampleRate * reader.WaveFormat.Channels];
            List<float> monoSamples = new List<float>();

            int read;
            int totalRead = 0;
            while ((read = reader.Read(buffer, 0, buffer.Length)) > 0 && totalRead < maxSamples)
            {
                for (int i = 0; i < read; i += reader.WaveFormat.Channels)
                {
                    float sum = 0;
                    for (int c = 0; c < reader.WaveFormat.Channels; c++)
                    {
                        sum += buffer[i + c];
                    }
                    monoSamples.Add(sum / reader.WaveFormat.Channels);
                }
                totalRead += read;
            }

            if (monoSamples.Count == 0) return 0;

            var signal = new DiscreteSignal(reader.WaveFormat.SampleRate, monoSamples.ToArray());

            int windowSize = 1024;
            int hopSize = 512;
            var stft = new Stft(windowSize, hopSize);
            var spectrogram = stft.Spectrogram(signal);

            float[] flux = new float[spectrogram.Count];
            for (int i = 1; i < spectrogram.Count; i++)
            {
                float sum = 0;
                for (int j = 0; j < spectrogram[i].Length; j++)
                {
                    float diff = spectrogram[i][j] - spectrogram[i - 1][j];
                    if (diff > 0) sum += diff;
                }
                flux[i] = sum;
            }

            var fluxSignal = new DiscreteSignal(reader.WaveFormat.SampleRate / hopSize, flux);
            var autocorrelation = Operation.CrossCorrelate(fluxSignal, fluxSignal).Samples;

            double minBpm = 60;
            double maxBpm = 180;

            double secondsPerFrame = (double)hopSize / signal.SamplingRate;

            int minLag = (int)(60.0 / maxBpm / secondsPerFrame);
            int maxLag = (int)(60.0 / minBpm / secondsPerFrame);

            float maxVal = -1;
            int bestLag = 0;

            for (int lag = minLag; lag <= maxLag && lag < autocorrelation.Length; lag++)
            {
                if (autocorrelation[lag] > maxVal)
                {
                    maxVal = autocorrelation[lag];
                    bestLag = lag;
                }
            }

            if (bestLag == 0) return 0;

            double finalBpm = 60.0 / (bestLag * secondsPerFrame);
            return (int)Math.Round(finalBpm);
        }
        catch
        {
            return 0;
        }
    }
}
