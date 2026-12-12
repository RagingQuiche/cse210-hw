using System;

public class Sequencer
{
    private int _bpm;
    private int _steps;
    private int _totalSamples;
    private double _masterVolume;
    private Trigger[] _sequence;

    public Sequencer(int bpm=120, int steps=16, int totalSamples=44100, double masterVolume=1.0)
    {
        if (bpm > 0)
        {
            _bpm = bpm;
        }
        else
        {
            _bpm = 1;
        }
        _steps = steps;
        _totalSamples = totalSamples;
        _masterVolume = masterVolume;
        _sequence = new Trigger[_steps];
    }

    public void SetSamplesPerStep()
    {
        int sampleRate = Program.sampleRate;
        double secondsPerBeat = 60.0 / _bpm;
        _totalSamples = (int)(secondsPerBeat * sampleRate);
    }

    public double[] RenderSequence()
    {
        double[] totalWaveform = new double[_totalSamples * _steps];

        for (int s = 0; s < _steps; s++)
        {
            Trigger trigger = _sequence[s];
            if (trigger != null && trigger.Playback())
            {
                double[] stepSamples = trigger.Synthesize(_totalSamples);
                int offset = s * _totalSamples;

                for (int n = 0; n < _totalSamples; n++)
                {
                    totalWaveform[offset + n] = stepSamples[n] * _masterVolume;
                }
            }
        }

        return totalWaveform;
    }

    public Trigger GetTrigger(int index)
    {
        return _sequence[index];
    }

    public void SetTrigger(int index, Trigger newTrigger)
    {
        if (index >= 0 && index <= _steps)
        {
            _sequence[index] = newTrigger;
        }
    }

    public void EmptyTrigger(int index)
    {
        if (index >= 0 && index <= _steps)
        {
            _sequence[index] = new Trigger();
        }
    }

    public double GetBpm()
    {
        return _bpm;
    }

    public int GetSteps()
    {
        return _steps;
    }
    public double GetMasterVolume()
    {
        return _masterVolume;
    }

    public void DisplaySequence()
{
    Console.WriteLine("Triggers:");
    for (int i = 0; i < _sequence.Length; i++)
    {
        Trigger trigger = _sequence[i];
        if (trigger == null || trigger.GetVoiceList().Count == 0)
        {
            Console.WriteLine($"{i + 1}. (Empty)");
        }
        else
        {
            List<Voice> voices = trigger.GetVoiceList();
            string[] names = new string[voices.Count];
            for (int v = 0; v < voices.Count; v++)
            {
                names[v] = voices[v].GetName();
            }
            Console.WriteLine($"{i + 1}. {string.Join(", ", names)}");
        }
    }
}
}