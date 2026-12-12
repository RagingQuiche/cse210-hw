using System;

public class Envelope
{
    private double _attack;
    private double _decay;
    private double _sustain;
    private double _release;

    public Envelope(double attack=0.25, double decay=0.25, double sustain=0.5, double release=0.25)
    {
        if (((attack + decay + release) < 1.001) && (0.0 <= attack) && (0.0 <= decay) && (0.0 <= sustain) && (sustain < 1.0) && (0.0 <= release))
        {
            _attack = attack;
            _decay = decay;
            _sustain = sustain;
            _release = release;
        }
        else
        {
            _attack = 0.25;
            _decay = 0.25;
            _sustain = 0.5;
            _release = 0.25;
            Console.WriteLine("Given values are out of bounds. Initializing at defualt values.");
        }
    }

    public double Gain(int timeStep, int totalSamples)
    {
        double current = (double)timeStep / (double)totalSamples;
        double decayTime = _attack + _decay;
        double releaseTime = (1.0 - _release);
        double gain;
        if (current < _attack)
        {
            gain = current / _attack;
        }
        else if (current < decayTime)
        {
            gain = 1 - (((current - _attack) / _decay) * (1.0 - _sustain));
        }
        else if (current < releaseTime)
        {
            gain = _sustain;
        }
        else
        {
            if (_release != 0)
            {
                gain = _sustain * (1.0 - ((current - releaseTime) / _release));
            }
            else
            {
                gain = _sustain;
            }
        }
        return gain;
    }

    public double GetAttack()
    {
        return _attack;
    }

    public double GetDecay()
    {
        return _decay;
    }

    public double GetSustain()
    {
        return _sustain;
    }

    public double GetRelease()
    {
        return _release;
    }

    public void SetAttack(double attack)
    {
        if (((attack + _decay + _release) < 1.001) && (attack >= 0.0))
        {
            _attack = attack;
        }
        else
        {
            Console.WriteLine("Make sure Attack, Decay, and Release do not exceed 1.0 before changing this value.");
        }
    }

    public void SetDecay(double decay)
    {
        if (((_attack + decay + _release) < 1.001) && (decay >= 0.0))
        {
            _decay = decay;
        }
        else
        {
            Console.WriteLine("Make sure Attack, Decay, and Release do not exceed 1.0 before changing this value.");
        }
    }

    public void SetSustain(double sustain)
    {
        if ((sustain <= 1.0) && (sustain >= 0.0))
        {
            _sustain = sustain;
        }
        else
        {
            Console.WriteLine("Make sure that Sustain does not exceed 1.0.");
        }
    }

    public void SetRelease(double release)
    {
        if (((_attack + _decay + release) < 1.001) && (release >= 0.0))
        {
            _release = release;
        }
        else
        {
            Console.WriteLine("Make sure the sum of Attack, Decay, and Release do not exceed 1.0 before changing this value.");
        }
    }
}