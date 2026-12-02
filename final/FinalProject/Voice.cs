using System;

public abstract class Voice
{
    protected Envelope _envelope;
    protected string _name;
    protected double[] _waveform;
    protected double _volume;
    protected double _frequency;

    protected virtual Voice(Envelope envelope, string name, double frequency, double[] waveform=null, double volume=1)
    {
        _envelope = envelope;
        _name = name;
        _frequency = frequency;
        _volume = volume;

        if (waveform == null)
        {
            _waveform = {1,0,0,0,0,0,0,0,0,0,0,0};
        }
        else
        {
            _waveform = waveform;
        }
    }
}