using System;

public abstract class MelodicVoice() : Voice
{
    private double _frequency;

    public MelodicVoice(Envelope envelope, string name, double[] waveform, double volume, double frequency) : base (envelope, name, waveform, volume)
    {
        _frequency = frequency;
    }
}