using System;

public class WavPlayer
{
    private string _filePath;
    private int _sampleRate;
    private SoundPlayer _player;

    public WavPlayer(string filePath, int sampleRate, SoundPlayer player)
    {
        _filePath = filePath;
        _sampleRate = sampleRate;
        _player = player;
    }

    public void SaveWav(double[] samples)
    {

    }

    public void PlayWav()
    {

    }

    public void Stop()
    {
        _player.Stop();
    }

    private byte[] ConvertToPCM(double[] samples)
    {
        byte[] placehold = new byte[]();
        return placehold;
    } 

    private byte[] BuildWavHeader(int byteCount)
    {
        byte[] placehold = new byte[]();
        return placehold;
    }
}