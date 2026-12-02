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
        int totalSamples = int.Parse(secondsPerBeat * sampleRate);
        return totalSamples;
    }

    public double[] RenderSequence()
    {
        double[] totalWaveform = new double[]();
        foreach (Trigger trigger in _sequence)
        {
            totalWaveform.Add(trigger.Synthesize(NEEDS WORK));  //TODO
        }
    }
}