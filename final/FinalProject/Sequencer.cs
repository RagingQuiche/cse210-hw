using System;

public class Sequencer
{
    private int _bpm;
    private Trigger[] _sequence;

    public Sequencer(int bpm, Trigger[] sequence)
    {
        _bpm = bpm;
        _sequence = sequence;
    }

    public int GetSamplesPerStep(int sampleRate)
    {
        double secondsPerBeat = 60 / _bpm;
        int totalSamples = (int)(secondsPerBeat * sampleRate);
        return totalSamples;
    }

    public double[] RenderSequence(int sequenceLength)
    {
        double[] totalWaveform = new double[sequenceLength];
        foreach (Trigger trigger in _sequence)
        {
            totalWaveform = [];  //TODO
        }
        return totalWaveform;
    }
}