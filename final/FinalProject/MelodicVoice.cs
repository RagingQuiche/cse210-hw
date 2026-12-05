using System;

public abstract class MelodicVoice : Voice
{
    private bool _heldNote;
    private bool _holdNote;
    public MelodicVoice(bool heldNote, bool holdNote, Envelope envelope, string name, double frequency, double volume, double[] waveform) : base (envelope, name, frequency, volume, waveform)
    {
        _heldNote = heldNote;
        _holdNote = holdNote;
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