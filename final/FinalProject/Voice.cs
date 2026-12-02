using System;

public abstract class Voice()
{
    protected Envelope _envelope;
    protected string _name;
    protected double[] _waveform;
    protected double _volume;

    public Voice(Envelope envelope, string name, double[] waveform = [1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0], double volume = 1)
    {
        _envelope = envelope;
        _name = name;
        _waveform = waveform;
        _volume = volume;
    }
}