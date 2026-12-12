using System;
using System.Diagnostics;
using NAudio.Wave;

public class MelodicVoice : Voice
{
    private bool _heldNote;
    private bool _holdNote;

    public MelodicVoice(bool heldNote, bool holdNote, Envelope envelope, string name, double frequency, double volume = 1.0, double[] waveform = null)
        : base(envelope, name, frequency, volume, waveform)
    {
        _heldNote = heldNote;
        _holdNote = holdNote;
        SetEnvelope(envelope);
    }

    public MelodicVoice(Envelope envelope, string name, double frequency, double volume = 1.0, double[] waveform = null)
        : base(envelope, name, frequency, volume, waveform)
    {
        _heldNote = false;
        _holdNote = false;
    }

    public bool GetHeldNote()
    {
        return _heldNote;
    }

    public bool GetHoldNote()
    {
        return _holdNote;
    }

    public void SetHeldNote(bool heldNote)
    {
        _heldNote = heldNote;
    }

    public void SetHoldNote(bool holdNote)
    {
        _holdNote = holdNote;
    }

    public override double[] GenerateSamples(int totalSamples)
    {
        double[] samples = new double[totalSamples];
        double harmonicSum = 0.0;
        foreach (double weight in _waveform)
        {
            harmonicSum += Math.Abs(weight);
        }
        for (int n = 0; n < totalSamples; n++)
        {
            double t = (double)n / Program.sampleRate;
            double rawWave = 0.0;
            for (int k = 1; k <= _waveform.Length; k++)
            {
                rawWave += _waveform[k - 1] * Math.Sin(2.0 * Math.PI * (k * _frequency) * t);
            }
            double wave = rawWave / harmonicSum;
            samples[n] = wave * _envelope.Gain(n, totalSamples) * _volume;
        }
        return samples;
    }

    public override void SetEnvelope(Envelope envelope)
    {
        _envelope = envelope;
        if (_heldNote == true)
        {
            _envelope.SetAttack(0.0);
        }
        if (_holdNote == true)
        {
            _envelope.SetRelease(0.0);
        }
    }
}