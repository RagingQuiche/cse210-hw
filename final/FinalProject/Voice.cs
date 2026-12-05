using System;

public abstract class Voice
{
    protected Envelope _envelope;
    protected string _name;
    protected double _frequency;
    protected double _volume;
    protected double[] _waveform;

    public Voice(Envelope envelope, string name, double frequency, double volume=1, double[] waveform=null)
    {
        _envelope = envelope;
        _name = name;
        _frequency = frequency;
        _volume = volume;

        if (waveform == null)
        {
            _waveform = [1,0,0,0,0,0,0,0,0,0,0,0];
        }
        else
        {
            _waveform = waveform;
        }
    }

    public virtual double[] GenerateSamples(int totalSamples)
    {
        double[] placehold = new double[44100];
        return placehold;                               //TODO
    }
}