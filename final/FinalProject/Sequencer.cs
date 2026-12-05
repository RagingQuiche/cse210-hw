using System;

public class Sequencer
{
    private int _bpm;
    private int _steps;
    private int _totalSamples;
    private double _masterVolume;
    private Trigger[] _sequence;

    public Sequencer(int bpm, int steps=16, int totalSamples=44100, double masterVolume=1.0)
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

    public void SetSamplesPerStep(int sampleRate)
    {
        double secondsPerBeat = 60.0 / (double)_bpm;
        _totalSamples = (int)(secondsPerBeat * sampleRate);
    }

    public double[] RenderSequence()
    {
        double[] totalWaveform = new double[_totalSamples * _steps];
        foreach (Trigger trigger in _sequence)
        {
            totalWaveform = [];  //TODO
        }
        return totalWaveform;
    }

    public Trigger GetTrigger(int index)
    {
        return _voices[index];
    }

    public void EmptyTrigger(int index)
    {
        ///TODO
    }
}