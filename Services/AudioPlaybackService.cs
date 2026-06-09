using System;
using System.Collections.Generic;
using NAudio.Wave;
using ResonanceVault.Models;

namespace ResonanceVault.Services;

public class AudioPlaybackService : IDisposable
{
    private WaveOutEvent? _outputDevice;
    private AudioFileReader? _audioFile;

    public event EventHandler? PlaybackStopped;

    public List<AudioDevice> GetAvailableDevices()
    {
        var discoveredDevices = new List<AudioDevice>();

        for (int n = -1; n < WaveOut.DeviceCount; n++)
        {
            var capabilities = WaveOut.GetCapabilities(n);
            discoveredDevices.Add(new AudioDevice(n, capabilities.ProductName));
        }

        return discoveredDevices;
    }

    public void PlayFile(string fullFilePath, int targetDeviceNumber, float playbackVolume)
    {
        Stop();

        _outputDevice = new WaveOutEvent { DeviceNumber = targetDeviceNumber };
        _outputDevice.PlaybackStopped += OnWaveOutPlaybackStopped;
        _audioFile = new AudioFileReader(fullFilePath) { Volume = playbackVolume };

        _outputDevice.Init(_audioFile);
        _outputDevice.Play();
    }

    private void OnWaveOutPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        PlaybackStopped?.Invoke(this, EventArgs.Empty);
    }

    public void SetVolume(float newVolume)
    {
        if (_audioFile != null)
        {
            _audioFile.Volume = newVolume;
        }
    }

    public void Stop()
    {
        if (_outputDevice != null)
        {
            _outputDevice.PlaybackStopped -= OnWaveOutPlaybackStopped;
            _outputDevice.Stop();
            _outputDevice.Dispose();
            _outputDevice = null;
        }

        if (_audioFile != null)
        {
            _audioFile.Dispose();
            _audioFile = null;
        }
    }

    public void Dispose()
    {
        Stop();
    }
}