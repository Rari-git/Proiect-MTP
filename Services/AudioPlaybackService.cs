using System;
using NAudio.Wave;

namespace ResonanceVault.Services;

public class AudioPlaybackService : IDisposable
{
    private WaveOutEvent _outputDevice;
    private AudioFileReader _audioFile;

    public void PlayFile(string fullFilePath)
    {
        StopPlayback();

        _outputDevice = new WaveOutEvent();
        _audioFile = new AudioFileReader(fullFilePath);
        
        _outputDevice.Init(_audioFile);
        _outputDevice.Play();
    }

    public void StopPlayback()
    {
        if (_outputDevice != null)
        {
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
        StopPlayback();
    }
}