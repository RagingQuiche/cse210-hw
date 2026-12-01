using System;

public class Envelope
{
    private double _attack;
    private double _decay;
    private double _sustain;
    private double _release;

    public Envelope(double attack=0.0, double decay=0.0, double sustain=0.0, double release=0.0)
    {
        _attack = attack;
        _decay = decay;
        _sustain = sustain;
        _release = release;
    }
}