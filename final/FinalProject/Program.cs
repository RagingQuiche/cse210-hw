using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

class Program
{
    public static readonly int sampleRate = 44100;

    static void Main(string[] args)
    {
        bool isRunning = true;
        while (isRunning)
        {
            if (!Directory.Exists(Path.Combine(AppContext.BaseDirectory, "sequences")))
            {
                Directory.CreateDirectory("sequences");
            }
            string[] sequences = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "sequences"), "*.txt");
            Console.WriteLine("Welcome to the sequencer/synthesizer program.\nPrevious Sequences:");
            int i = 1;
            foreach (string file in sequences)
            {
                Console.WriteLine($"{i}. {Path.GetFileNameWithoutExtension(file)}");
                i++;
            }
            Console.Write($"{i}. Make new sequence\n{i+1}. Exit\nChoice: ");
            string sequenceInput = Console.ReadLine();
            int pickSequence = int.Parse(sequenceInput);
            string filePath = "";

            Sequencer activeSequencer = new Sequencer();
            if (pickSequence == i)
            {
                Console.Write("Enter the name of the sequencer (please don't type something invalid): ");
                filePath = Path.Combine(AppContext.BaseDirectory, "sequences", Console.ReadLine() + ".txt");
            }
            else if (pickSequence == (i+1))
            {
                isRunning = false;
                break;
            }
            else
            {
                filePath = sequences[pickSequence - 1];
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string headerLine = reader.ReadLine();
                    if (headerLine != null)
                    {
                        string[] headerParts = headerLine.Split('|');
                        int bpm = int.Parse(headerParts[0], CultureInfo.InvariantCulture);
                        int steps = int.Parse(headerParts[1], CultureInfo.InvariantCulture);
                        double masterVolume = double.Parse(headerParts[2], CultureInfo.InvariantCulture);

                        activeSequencer = new Sequencer(bpm, steps, 0, masterVolume);
                        activeSequencer.SetSamplesPerStep(sampleRate);

                        for (int s = 0; s < steps; s++)
                        {
                            activeSequencer.SetTrigger(s, new Trigger());
                        }

                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (string.IsNullOrWhiteSpace(line))
                            {
                                continue;
                            }

                            string[] parts = line.Split('|');
                            int stepIndex = int.Parse(parts[0], CultureInfo.InvariantCulture);
                            string voiceType = parts[1];
                            string name = parts[2];
                            double frequency = double.Parse(parts[3], CultureInfo.InvariantCulture);
                            double volume = double.Parse(parts[4], CultureInfo.InvariantCulture);

                            // Parse the 12-harmonic waveform weights
                            string[] waveStrings = parts[5].Split(',');
                            double[] waveform = new double[12];
                            for (int w = 0; w < 12; w++)
                            {
                                waveform[w] = double.Parse(waveStrings[w], CultureInfo.InvariantCulture);
                            }

                            // Parse the 4 ADSR Envelope values and build the Envelope
                            string[] envStrings = parts[6].Split(',');
                            double attack = double.Parse(envStrings[0], CultureInfo.InvariantCulture);
                            double decay = double.Parse(envStrings[1], CultureInfo.InvariantCulture);
                            double sustain = double.Parse(envStrings[2], CultureInfo.InvariantCulture);
                            double release = double.Parse(envStrings[3], CultureInfo.InvariantCulture);
                            Envelope envelope = new Envelope(attack, decay, sustain, release);

                            // Instantiate the matching concrete Voice subclass
                            Voice loadedVoice = null;
                            if (voiceType == "MELODIC")
                            {
                                loadedVoice = new MelodicVoice(envelope, name, frequency, waveform, volume);
                            }
                            else if (voiceType == "PERCUSSIVE")
                            {
                                loadedVoice = new PercussiveVoice(envelope, name, frequency, waveform, volume);
                            }

                            // Attach the reconstructed Voice to its Trigger step
                            if (loadedVoice != null)
                            {
                                Trigger targetTrigger = activeSequencer.GetTrigger(stepIndex);
                                targetTrigger.AddVoice(loadedVoice);
                            }
                        }
                    }
                }
            }

            bool mainMenu = true;
            while (mainMenu)
            {
                Console.WriteLine($"{Path.GetFileNameWithoutExtension(filePath)} menu:");
                Console.Write("1. Play Sequence\n2. View Triggers\n3. Change Envelope\n4. Change Filename\n5. Save Sequence\n6. Exit to Sequence Selection\nChoice: ");
                string switchString1 = Console.ReadLine();
                int switch1 = int.Parse(switchString1);
                switch (switch1)
                {
                    case 1:

                    break;

                    case 5:
                    if (File.Exists(filePath))
                    {
                        using (StreamWriter writer = new StreamWriter(filePath, false))
                        {
                            // 1. Write the Sequencer header line: bpm|steps|masterVolume
                            string header = string.Format(
                                CultureInfo.InvariantCulture,
                                "{0}|{1}|{2}",
                                activeSequencer.GetBpm(),
                                activeSequencer.GetSteps(),
                                activeSequencer.GetMasterVolume()
                            );
                            writer.WriteLine(header);

                            // 2. Loop through every Trigger step in the Sequencer
                            for (int stepIndex = 0; stepIndex < activeSequencer.GetSteps(); stepIndex++)
                            {
                                Trigger trigger = activeSequencer.GetTrigger(stepIndex);

                                // Skip null or empty rest steps
                                if (trigger == null)
                                {
                                    continue;
                                }

                                List<Voice> voices = trigger.GetVoiceList();
                                for (int v = 0; v < voices.Count; v++)
                                {
                                    Voice voice = voices[v];

                                    // Identify the concrete Voice subclass
                                    string voiceType = "UNKNOWN";
                                    if (voice is MelodicVoice)
                                    {
                                        voiceType = "MELODIC";
                                    }
                                    else if (voice is PercussiveVoice)
                                    {
                                        voiceType = "PERCUSSIVE";
                                    }

                                    // Sanitize name so stray '|' characters cannot break column splitting
                                    string safeName = voice.GetName().Replace("|", "_");

                                    // Flatten the 12-harmonic waveform array into comma-separated values
                                    double[] waveform = voice.GetWaveform();
                                    string[] waveStrings = new string[waveform.Length];
                                    for (int w = 0; w < waveform.Length; w++)
                                    {
                                        waveStrings[w] = waveform[w].ToString(CultureInfo.InvariantCulture);
                                    }
                                    string waveformData = string.Join(",", waveStrings);

                                    // Flatten the Envelope fields into comma-separated values
                                    Envelope env = voice.GetEnvelope();
                                    string envelopeData = string.Format(
                                        CultureInfo.InvariantCulture,
                                        "{0},{1},{2},{3}",
                                        env.GetAttack(),
                                        env.GetDecay(),
                                        env.GetSustain(),
                                        env.GetRelease()
                                    );

                                    // Combine into one delimited line:
                                    // stepIndex|TYPE|name|frequency|volume|w0,w1...w11|attack,decay,sustain,release
                                    string voiceLine = string.Format(
                                        CultureInfo.InvariantCulture,
                                        "{0}|{1}|{2}|{3}|{4}|{5}|{6}",
                                        stepIndex,
                                        voiceType,
                                        safeName,
                                        voice.GetFrequency(),
                                        voice.GetVolume(),
                                        waveformData,
                                        envelopeData
                                    );

                                    writer.WriteLine(voiceLine);
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Target sequence file does not exist.");
                    }
                    break;
                }
            }   
        }
    }
}