using System;

public class Trigger()
{
    private List<Voice> _voices;

    public Trigger(List<Voice> voices=[])
    {
        _voices = voices;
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
}