using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

class Program
{
    public static readonly int sampleRate = 44100;

    static void Main(string[] args)
    {
        string sequencesFolder = Path.Combine(AppContext.BaseDirectory, "sequences");

        bool isRunning = true;
        while (isRunning)
        {
            if (!Directory.Exists(sequencesFolder))
            {
                Directory.CreateDirectory(sequencesFolder);
            }

            string[] sequences = Directory.GetFiles(sequencesFolder, "*.txt");
            Console.WriteLine("Welcome to the sequencer/synthesizer program.\nPrevious Sequences:");
            int i = 1;
            foreach (string file in sequences)
            {
                Console.WriteLine($"{i}. {Path.GetFileNameWithoutExtension(file)}");
                i++;
            }
            Console.Write($"{i}. Make new sequence\n{i + 1}. Exit\nChoice: ");
            string sequenceInput = Console.ReadLine();
            int pickSequence = int.Parse(sequenceInput);
            string filePath = "";

            Sequencer activeSequencer = new Sequencer();
            if (pickSequence == i)
            {
                Console.Write("Enter the name of the sequencer (please don't type something invalid): ");
                filePath = Path.Combine(sequencesFolder, Console.ReadLine() + ".txt");

                activeSequencer.SetSamplesPerStep();
                for (int s = 0; s < activeSequencer.GetSteps(); s++)
                {
                    activeSequencer.SetTrigger(s, new Trigger());
                }
            }
            else if (pickSequence == (i + 1))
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
                        activeSequencer.SetSamplesPerStep();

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

                            string[] waveStrings = parts[5].Split(',');
                            double[] waveform = new double[12];
                            for (int w = 0; w < 12; w++)
                            {
                                waveform[w] = double.Parse(waveStrings[w], CultureInfo.InvariantCulture);
                            }

                            string[] envStrings = parts[6].Split(',');
                            double attack = double.Parse(envStrings[0], CultureInfo.InvariantCulture);
                            double decay = double.Parse(envStrings[1], CultureInfo.InvariantCulture);
                            double sustain = double.Parse(envStrings[2], CultureInfo.InvariantCulture);
                            double release = double.Parse(envStrings[3], CultureInfo.InvariantCulture);
                            Envelope envelope = new Envelope(attack, decay, sustain, release);

                            Voice loadedVoice = null;
                            if (voiceType == "SQUARE")
                            {
                                bool heldNote = false;
                                bool holdNote = false;
                                if (parts.Length > 7)
                                {
                                    string[] noteFlags = parts[7].Split(',');
                                    heldNote = bool.Parse(noteFlags[0]);
                                    holdNote = bool.Parse(noteFlags[1]);
                                }
                                loadedVoice = new SquareWaveVoice(heldNote, holdNote, envelope, name, frequency, volume, waveform);
                            }
                            else if (voiceType == "MELODIC")
                            {
                                bool heldNote = false;
                                bool holdNote = false;
                                if (parts.Length > 7)
                                {
                                    string[] noteFlags = parts[7].Split(',');
                                    heldNote = bool.Parse(noteFlags[0]);
                                    holdNote = bool.Parse(noteFlags[1]);
                                }
                                loadedVoice = new MelodicVoice(heldNote, holdNote, envelope, name, frequency, volume, waveform);
                            }
                            else if (voiceType == "PERCUSSIVE")
                            {
                                double dropoff = 0.0;
                                if (parts.Length > 7)
                                {
                                    dropoff = double.Parse(parts[7], CultureInfo.InvariantCulture);
                                }
                                loadedVoice = new PercussiveVoice(dropoff, envelope, name, frequency, volume, waveform);
                            }

                            if (loadedVoice != null && stepIndex >= 0 && stepIndex < steps)
                            {
                                Trigger targetTrigger = activeSequencer.GetTrigger(stepIndex);
                                targetTrigger.AddVoice(loadedVoice);
                            }
                        }
                    }
                }
            }
            string filePathStripped = Path.GetFileNameWithoutExtension(filePath);
            WavPlayer player = new WavPlayer(Path.Combine(sequencesFolder, filePathStripped + ".wav"));
            Envelope defaultEnv = new Envelope();
            bool mainMenu = true;
            while (mainMenu)
            {   
                Console.WriteLine($"{filePathStripped} menu:");
                Console.Write("1. Play Sequence\n2. View Triggers\n3. Change Envelope\n4. Change Filename\n5. Save Sequence\n6. Exit to Sequence Selection\nChoice: ");
                string switchString1 = Console.ReadLine();
                int switch1 = int.Parse(switchString1);
                switch (switch1)
                {
                    case 1:
                        double[] saveWaveform = activeSequencer.RenderSequence();
                        player.SaveWav(saveWaveform);
                        player.PlayWav();

                        Console.Write("Playing sequence... Press Enter to stop or move on: ");
                        Console.ReadLine();
                        player.Stop();
                        break;
                    
                    case 2:
                        bool viewingTriggers = true;
                        while (viewingTriggers)
                        {
                            activeSequencer.DisplaySequence();
                            int exitStep = activeSequencer.GetSteps() + 1;
                            Console.Write($"{exitStep}. Exit\nPick a Trigger to view or exit: ");
                            string triggerIndexString = Console.ReadLine();
                            int triggerIndex = int.Parse(triggerIndexString);

                            if (triggerIndex == exitStep)
                            {
                                viewingTriggers = false;
                                break;
                            }

                            Trigger activeTrigger = activeSequencer.GetTrigger(triggerIndex - 1);
                            if (activeTrigger == null)
                            {
                                Console.WriteLine("Invalid trigger selection.");
                                continue;
                            }

                            bool editingTrigger = true;
                            while (editingTrigger)
                            {
                                Console.WriteLine($"\n--- Step {triggerIndex} Voices ---");
                                List<Voice> voices = activeTrigger.GetVoiceList();
                                for (int v = 0; v < voices.Count; v++)
                                {
                                    Voice currentVoice = voices[v];
                                    Console.WriteLine($"{v + 1}. {currentVoice.GetName()} (Freq: {currentVoice.GetFrequency()} Hz, Vol: {currentVoice.GetVolume()})");
                                }
                                if (voices.Count == 0)
                                {
                                    Console.WriteLine("(No voices on this step)");
                                }

                                Console.Write("\n1. Add Voice\n2. Edit Voice\n3. Remove Voice\n4. Clear All Voices on Step\n5. Back to Triggers\nChoice: ");
                                string triggerMenuString = Console.ReadLine();
                                int triggerMenuChoice = int.Parse(triggerMenuString);

                                switch (triggerMenuChoice)
                                {
                                    case 1:
                                        Console.Write("Select Voice Type:\n1. MelodicVoice\n2. SquareWaveVoice\n3. PercussiveVoice\nChoice: ");
                                        string voiceTypeString = Console.ReadLine();
                                        int voiceTypeChoice = int.Parse(voiceTypeString);

                                        Console.Write("Voice Name: ");
                                        string newName = Console.ReadLine();

                                        Console.Write("Frequency (Hz): ");
                                        double newFreq = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                                        Console.Write("Volume (0.0 to 1.0): ");
                                        double newVol = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                                        Voice createdVoice = null;

                                        switch (voiceTypeChoice)
                                        {
                                            case 1:
                                                Console.Write("Held note from previous step? (true/false): ");
                                                bool melHeld = bool.Parse(Console.ReadLine());
                                                Console.Write("Hold note into next step? (true/false): ");
                                                bool melHold = bool.Parse(Console.ReadLine());
                                                createdVoice = new MelodicVoice(melHeld, melHold, defaultEnv, newName, newFreq, newVol, null);
                                                break;

                                            case 2:
                                                Console.Write("Held note from previous step? (true/false): ");
                                                bool sqHeld = bool.Parse(Console.ReadLine());
                                                Console.Write("Hold note into next step? (true/false): ");
                                                bool sqHold = bool.Parse(Console.ReadLine());
                                                createdVoice = new SquareWaveVoice(sqHeld, sqHold, defaultEnv, newName, newFreq, newVol, null);
                                                break;

                                            case 3:
                                                Console.Write("Dropoff rate (e.g. 5.0): ");
                                                double dropoff = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                                                createdVoice = new PercussiveVoice(dropoff, defaultEnv, newName, newFreq, newVol, null);
                                                break;

                                            default:
                                                Console.WriteLine("Invalid voice type.");
                                                break;
                                        }

                                        if (createdVoice != null)
                                        {
                                            activeTrigger.AddVoice(createdVoice);
                                            Console.WriteLine($"Added {newName} to step {triggerIndex}.");
                                        }
                                        break;

                                    case 2:
                                        if (voices.Count == 0)
                                        {
                                            Console.WriteLine("No voices available to edit.");
                                            break;
                                        }

                                        Console.Write($"Pick a Voice to edit (1-{voices.Count}): ");
                                        int editVoiceIndex = int.Parse(Console.ReadLine()) - 1;
                                        if (editVoiceIndex < 0 || editVoiceIndex >= voices.Count)
                                        {
                                            Console.WriteLine("Invalid voice selection.");
                                            break;
                                        }

                                        Voice selectedVoice = voices[editVoiceIndex];
                                        bool editingVoice = true;
                                        while (editingVoice)
                                        {
                                            Console.WriteLine($"\nEditing '{selectedVoice.GetName()}':");
                                            Console.Write("1. Create Custom Envelope\n2. Customize Waveform (12 Harmonics)\n3. Change Volume\n4. Change Name\n5. Change Frequency\n6. Back to Step Menu\nChoice: ");
                                            string editMenuString = Console.ReadLine();
                                            int editMenuChoice = int.Parse(editMenuString);

                                            switch (editMenuChoice)
                                            {
                                                case 1:
                                                    Console.WriteLine("Enter ADSR values (Attack + Decay + Release must be <= 1.0):");
                                                    Console.Write("Attack (0.0 - 1.0): ");
                                                    double customAttack = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                                                    Console.Write("Decay (0.0 - 1.0): ");
                                                    double customDecay = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                                                    Console.Write("Sustain (0.0 - 1.0): ");
                                                    double customSustain = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                                                    Console.Write("Release (0.0 - 1.0): ");
                                                    double customRelease = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                                                    Envelope customEnv = new Envelope(customAttack, customDecay, customSustain, customRelease);
                                                    selectedVoice.SetEnvelope(customEnv);
                                                    Console.WriteLine("Envelope updated.");
                                                    break;

                                                case 2:
                                                    double[] customWaveform = new double[12];
                                                    Console.WriteLine("Enter weights (-1.0 to 1.0) for each of the 12 harmonics:");
                                                    for (int h = 0; h < 12; h++)
                                                    {
                                                        Console.Write($"Harmonic {h + 1}: ");
                                                        customWaveform[h] = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                                                    }
                                                    selectedVoice.SetWaveform(customWaveform);
                                                    Console.WriteLine("Waveform updated.");
                                                    break;

                                                case 3:
                                                    Console.Write($"Current Volume: {selectedVoice.GetVolume()}. Enter new Volume (0.0 - 1.0): ");
                                                    double updatedVol = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                                                    selectedVoice.SetVolume(updatedVol);
                                                    Console.WriteLine("Volume updated.");
                                                    break;

                                                case 4:
                                                    Console.Write($"Current Name: {selectedVoice.GetName()}. Enter new Name: ");
                                                    string updatedName = Console.ReadLine();
                                                    selectedVoice.SetName(updatedName);
                                                    Console.WriteLine("Name updated.");
                                                    break;

                                                case 5:
                                                    Console.Write($"Current Frequency: {selectedVoice.GetFrequency()} Hz. Enter new Frequency: ");
                                                    double updatedFreq = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                                                    selectedVoice.SetFrequency(updatedFreq);
                                                    Console.WriteLine("Frequency updated.");
                                                    break;

                                                case 6:
                                                    editingVoice = false;
                                                    break;

                                                default:
                                                    Console.WriteLine("Invalid choice.");
                                                    break;
                                            }
                                        }
                                        break;

                                    case 3:
                                        if (voices.Count == 0)
                                        {
                                            Console.WriteLine("No voices to remove.");
                                            break;
                                        }
                                        Console.Write($"Pick a Voice to remove (1-{voices.Count}): ");
                                        int removeVoiceIndex = int.Parse(Console.ReadLine()) - 1;
                                        activeTrigger.RemoveVoice(removeVoiceIndex);
                                        Console.WriteLine("Voice removed.");
                                        break;

                                    case 4:
                                        activeSequencer.EmptyTrigger(triggerIndex - 1);
                                        activeTrigger = activeSequencer.GetTrigger(triggerIndex - 1);
                                        Console.WriteLine($"Step {triggerIndex} cleared.");
                                        break;

                                    case 5:
                                        editingTrigger = false;
                                        break;

                                    default:
                                        Console.WriteLine("Invalid choice.");
                                        break;
                                }
                            }
                        }
                        break;

                    case 3:
                        Console.WriteLine("Enter ADSR values (Attack + Decay + Release must be <= 1.0):");
                        Console.Write("Attack (0.0 - 1.0): ");
                        double attack = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                        Console.Write("Decay (0.0 - 1.0): ");
                        double decay = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                        Console.Write("Sustain (0.0 - 1.0): ");
                        double sustain = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                        Console.Write("Release (0.0 - 1.0): ");
                        double release = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                        defaultEnv = new Envelope(attack, decay, sustain, release);
                        Console.WriteLine("Envelope updated.");
                        break;

                    case 4:
                        Console.Write("Enter new sequence name: ");
                        string newSeqName = Console.ReadLine();
                        string newFilePath = Path.Combine(sequencesFolder, newSeqName + ".txt");
                        filePathStripped = newSeqName;

                        if (File.Exists(filePath))
                        {
                            if (File.Exists(newFilePath))
                            {
                                File.Delete(newFilePath);
                            }
                            File.Move(filePath, newFilePath);
                        }

                        filePath = newFilePath;
                        player.SetFilePath(Path.Combine(sequencesFolder, newSeqName + ".wav"));
                        Console.WriteLine($"Filename changed to {newSeqName}.");
                        break;

                    case 5:
                        if (!string.IsNullOrWhiteSpace(filePath))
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

                                        string voiceType = "UNKNOWN";
                                        string extraData = "";
                                        if (voice is SquareWaveVoice)
                                        {
                                            SquareWaveVoice sq = (SquareWaveVoice)voice;
                                            voiceType = "SQUARE";
                                            extraData = string.Format(
                                                CultureInfo.InvariantCulture,
                                                "{0},{1}",
                                                sq.GetHeldNote(),
                                                sq.GetHoldNote()
                                            );
                                        }
                                        else if (voice is MelodicVoice)
                                        {
                                            MelodicVoice mel = (MelodicVoice)voice;
                                            voiceType = "MELODIC";
                                            extraData = string.Format(
                                                CultureInfo.InvariantCulture,
                                                "{0},{1}",
                                                mel.GetHeldNote(),
                                                mel.GetHoldNote()
                                            );
                                        }
                                        else if (voice is PercussiveVoice)
                                        {
                                            PercussiveVoice perc = (PercussiveVoice)voice;
                                            voiceType = "PERCUSSIVE";
                                            extraData = perc.GetDropoff().ToString(CultureInfo.InvariantCulture);
                                        }

                                        string safeName = voice.GetName().Replace("|", "_");

                                        double[] waveform = voice.GetWaveform();
                                        string[] waveStrings = new string[waveform.Length];
                                        for (int w = 0; w < waveform.Length; w++)
                                        {
                                            waveStrings[w] = waveform[w].ToString(CultureInfo.InvariantCulture);
                                        }
                                        string waveformData = string.Join(",", waveStrings);

                                        Envelope env = voice.GetEnvelope();
                                        string envelopeData = string.Format(
                                            CultureInfo.InvariantCulture,
                                            "{0},{1},{2},{3}",
                                            env.GetAttack(),
                                            env.GetDecay(),
                                            env.GetSustain(),
                                            env.GetRelease()
                                        );

                                        string voiceLine = string.Format(
                                            CultureInfo.InvariantCulture,
                                            "{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}",
                                            stepIndex,
                                            voiceType,
                                            safeName,
                                            voice.GetFrequency(),
                                            voice.GetVolume(),
                                            waveformData,
                                            envelopeData,
                                            extraData
                                        );

                                        writer.WriteLine(voiceLine);
                                    }
                                }
                            }
                            Console.WriteLine("Sequence saved.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid target sequence file path.");
                        }
                        break;

                    case 6:
                        player.Stop();
                        mainMenu = false;
                        break;
                }
            }
        }
    }
}