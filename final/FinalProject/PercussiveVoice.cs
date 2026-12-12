using System;

public class PercussiveVoice : Voice
{
    private double _dropoff;

    public PercussiveVoice(double dropoff, Envelope envelope, string name, double frequency, double volume = 1.0, double[] waveform = null)
        : base(envelope, name, frequency, volume, waveform)
    {
        _dropoff = dropoff;
    }

    public PercussiveVoice(Envelope envelope, string name, double frequency, double volume = 1.0, double[] waveform = null)
        : base(envelope, name, frequency, volume, waveform)
    {
        _dropoff = 0.0;
    }

    public double GetDropoff()
    {
        return _dropoff;
    }

    public void SetDropoff(double dropoff)
    {
        _dropoff = dropoff;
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
            double progress = (double)n / totalSamples;
            double rawWave = 0.0;
            for (int k = 1; k <= _waveform.Length; k++)
            {
                rawWave += _waveform[k - 1] * Math.Sin(2.0 * Math.PI * (k * _frequency) * t);
            }
            double dropoffGain = Math.Exp(-_dropoff * progress);
            double wave = rawWave / harmonicSum;
            samples[n] = wave * _envelope.Gain(n, totalSamples) * dropoffGain * _volume;
        }
        return samples;
    }
}