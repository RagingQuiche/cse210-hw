using System;

public abstract class PercussiveVoice : Voice
{
    private double _dropoff;
    public PercussiveVoice(double dropoff, Envelope envelope, string name, double frequency, double volume, double[] waveform) : base (envelope, name, frequency, volume, waveform)
    {
        _dropoff = dropoff;
        if (waveform == null)
        {
            _waveform = [1,0,0,0,0,0,0,0,0,0,0,0];
        }
        else
        {
            _waveform = waveform;
        }
    }

    public override double[] GenerateSamples(int totalSamples)
    {
        double[] placehold = new double[44100];
        return placehold;       //TODO
    }
}