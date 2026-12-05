using System;

public abstract class SquareWaveVoice : MelodicVoice
{
    public SquareWaveVoice(bool heldNote, bool holdNote, Envelope envelope, string name, double frequency, double volume, double[] waveform) : base (heldNote, holdNote, envelope, name, frequency, volume, waveform)
    {
        if (waveform == null)
        {
            _waveform = [1,0,1,0,1,0,1,0,1,0,1,0];
        }
        else
        {
            _waveform = waveform;
        }
    }
}