using System;
using NAudio;
using NAudio.Wave;
using NAudio.Wave.Alsa;

public class WavPlayer
{
    private string _filePath;
    private IWavePlayer _player;
    private WaveFileReader _reader;
    private int _sampleRate;

    public WavPlayer(string filePath, int sampleRate = 44100)
    {
        _filePath = filePath;
        _sampleRate = sampleRate;
        _reader = null;
        _player = CreatePlayer();
    }

    private IWavePlayer CreatePlayer()
    {
        if (OperatingSystem.IsLinux())
        {
            return new AlsaOut();
        }
        else if (OperatingSystem.IsWindows())
        {
            return new WaveOut();
        }
        else
        {
            throw new PlatformNotSupportedException("This program is only supported on Windows or Linux.");
        }
    }

    public void SaveWav(double[] samples)
    {
        Stop();

        WaveFormat format = new WaveFormat(_sampleRate, 16, 1);
        using (WaveFileWriter writer = new WaveFileWriter(_filePath, format))
        {
            for (int i = 0; i < samples.Length; i++)
            {
                double clamped = Math.Clamp(samples[i], -1.0, 1.0);
                writer.WriteSample((float)clamped);
            }
        }
    }

    public void PlayWav()
    {
        Stop();

        _player = CreatePlayer();
        _reader = new WaveFileReader(_filePath);
        _player.Init(_reader);
        _player.Play();
    }

    public void Stop()
    {
        if (_player != null)
        {
            _player.Stop();
            _player.Dispose();
            _player = null;
        }

        if (_reader != null)
        {
            _reader.Dispose();
            _reader = null;
        }
    }

    public void SetFilePath(string filePath)
    {
        _filePath = filePath;
    }
}