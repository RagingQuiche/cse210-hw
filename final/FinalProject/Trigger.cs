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
        _voices.RemoveAt(index);
    }

    public void AddVoice(Voice voice)
    {
        _voices.Add(voice);
    }

    public double[] Synthesize(int totalSamples)
    {
        double[] placehold = new double[totalSamples];
        return placehold;                                       //TODO
    }

    public List<Voice> GetVoiceList()
    {
        return _voices;
    }
}