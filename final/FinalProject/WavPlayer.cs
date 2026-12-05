using System;
using NAudio;
using NAudio.Wave;
using NAudio.Wave.Alsa;

public class WavPlayer
{
    private string _filePath;
    private IWavePlayer _player;

    public WavPlayer(string filePath)
    {
        _filePath = filePath;
        if (OperatingSystem.IsLinux())
        {
            _player = new AlsaOut();
        }
        else if (OperatingSystem.IsWindows())
        {
            _player = new WaveOut();
        }
        else
        {
            throw new PlatformNotSupportedException("This program is only supported on Windows or Linux.");
        }
    }

    public void SaveWav(double[] samples)
    {
        //TODO
    }

    public void PlayWav()
    {
        //TODO
    }

    public void Stop()
    {
        ///TODO
    }
}