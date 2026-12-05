using System;

public class Sequencer
{
    private int _bpm;
    private int _steps;
    private int _totalSamples;
    private double _masterVolume;
    private Trigger[] _sequence;

    public Sequencer(int bpm, int _steps=16, int _totalSamples=0, double masterVolume=1.0)
    {
        _bpm = bpm;
        _steps = steps;
        _totalSamples = totalSamples;
        _masterVolume = masterVolume;
        _sequence = new Trigger[_steps];
    }

    public void SetSamplesPerStep(int sampleRate)
    {
        double secondsPerBeat = 60 / _bpm;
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
}