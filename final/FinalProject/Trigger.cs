using System;

public class Trigger
{
    private List<Voice> _voices;

    public Trigger()
    {
        _voices = new List<Voice>();
    }

    public bool Playback()
    {
        if (_voices.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void RemoveVoice(int index)
    {
        if (index >= 0 && index < _voices.Count)
        {
            _voices.RemoveAt(index);
        }
    }

    public void AddVoice(Voice voice)
    {
        _voices.Add(voice);
    }

    public double[] Synthesize(int totalSamples)
    {
        double[] mixed = new double[totalSamples];

        if (_voices.Count == 0)
        {
            return mixed;
        }

        for (int v = 0; v < _voices.Count; v++)
        {
            double[] voiceSamples = _voices[v].GenerateSamples(totalSamples);
            for (int n = 0; n < totalSamples; n++)
            {
                mixed[n] += voiceSamples[n];
            }
        }

        // Normalize by voice count to prevent clipping on polyphonic steps
        double scale = 1.0 / _voices.Count;
        for (int n = 0; n < totalSamples; n++)
        {
            mixed[n] *= scale;
        }
        return mixed;
    }

    public List<Voice> GetVoiceList()
    {
        return _voices;
    }
}