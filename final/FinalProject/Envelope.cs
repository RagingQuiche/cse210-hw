using System;

public class Envelope
{
    private double _attack;
    private double _decay;
    private double _sustain;
    private double _release;

    public Envelope(double attack=0.25, double decay=0.25, double sustain=0.5, double release=0.25,)
    {
        _attack = attack;
        _decay = decay;
        _sustain = sustain;
        _release = release;
    }
}