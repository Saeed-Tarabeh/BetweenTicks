// Offline C# 5. All times in seconds, frequencies in Hz, gains linear.
// From the repo root in Windows PowerShell:
// Add-Type -Path .\ArtProduction\Audio\ClockworkAudio.cs
// [ClockworkAudio]::Generate((Join-Path $PWD 'ArtProduction\Audio\SFX'))
// Use a fresh shell and a new empty output folder for a comparison run.
using System;
using System.IO;
using System.Linq;
using System.Text;

public sealed class ClockworkAudio
{
    const int Rate = 48000;
    const double Tau = 2 * Math.PI;
    readonly double[] mix;
    readonly bool loop;
    uint seed;

    ClockworkAudio(int id, double seconds)
    {
        mix = new double[(int)Math.Round(Rate * seconds)];
        loop = id >= 44 && id <= 48;
        seed = (uint)(74000 + id);
    }

    double Noise()
    {
        seed ^= seed << 13;
        seed ^= seed >> 17;
        seed ^= seed << 5;
        return seed / 2147483648.0 - 1;
    }

    // Difference of low-pass filters isolates a band. Warm up on the same
    // noise period so the filter state continues through the wrap.
    double[] Grain(int length, double low, double high)
    {
        double[] values = new double[length];
        for (int i = 0; i < length; i++) values[i] = Noise();
        double slow = 0, fast = 0;
        double a = 1 - Math.Exp(-Tau * low / Rate), b = 1 - Math.Exp(-Tau * high / Rate);
        for (int i = -length; i < length; i++)
        {
            double x = values[i < 0 ? i + length : i];
            slow += a * (x - slow);
            fast += b * (x - fast);
            if (i >= 0) values[i] = fast - slow;
        }
        return values;
    }

    // Exponential ring-down with a soft attack and optional transient pitch drop.
    void Ring(double at, double hz, double decay, double gain, double attack = .001, double drop = 0)
    {
        int start = (int)Math.Round(at * Rate);
        for (int i = start; i < mix.Length; i++)
        {
            double t = (i - start) / (double)Rate;
            double phase = hz * t + drop * .025 * (1 - Math.Exp(-t / .025));
            mix[i] += gain * (1 - Math.Exp(-t / attack)) * Math.Exp(-t / decay) * Math.Sin(Tau * phase);
        }
    }

    void Air(double at, double length, double low, double high, double gain, double attack = .001)
    {
        int start = (int)Math.Round(at * Rate);
        double[] band = Grain((int)Math.Round(length * Rate), low, high);
        for (int i = 0; i < band.Length && start + i < mix.Length; i++)
        {
            double t = i / (double)Rate;
            mix[start + i] += gain * band[i] * (1 - Math.Exp(-t / attack)) *
                              Math.Pow(1 - t / length, 3);
        }
    }

    // A dull contact with two inharmonic steel modes and a short friction burst.
    void Tap(double at, double hz, double gain)
    {
        Ring(at, hz, .023, gain, .0007, hz * .11);
        Ring(at, hz * 2.63, .036, gain * .36);
        Ring(at, hz * 4.17, .013, gain * .18);
        Air(at, .048, 750, 4600, gain * 1.4);
    }

    // Felt-struck tine, with slightly stretched partials and a quiet hammer.
    void Tine(double at, double hz, double gain, double decay)
    {
        Ring(at, hz, decay, gain, .007);
        Ring(at, hz * 1.004, decay * .77, gain * .31, .008);
        Ring(at, hz * 2.006, decay * .48, gain * .28, .003);
        Ring(at, hz * 3.02, decay * .29, gain * .12, .002);
        Air(at, .056, 420, 2200, gain * .22);
    }

    // Whole cycle counts per clip, including the slow motor modulation.
    void Bed(int cycles, int pulses, double low, double high, double grit, double gain)
    {
        double[] band = Grain(mix.Length, low, high);
        for (int i = 0; i < mix.Length; i++)
        {
            double u = Tau * i / mix.Length;
            double phase = cycles * u + .26 * Math.Sin(2 * u);
            double motor = Math.Sin(phase) + .31 * Math.Sin(phase * 2 + .5);
            mix[i] += gain * (.76 + .19 * Math.Sin(pulses * u) + .05 * Math.Sin(3 * u)) *
                      (motor + grit * band[i]);
        }
    }

    static double Fade(double x)
    {
        return .5 - .5 * Math.Cos(Math.PI * Math.Min(1, x));
    }

    void Save(string path, double peak)
    {
        int n = mix.Length, origin = 0;
        if (loop)
        {
            // Rotate to a low-difference join within 10 ms. Never splice or drop samples.
            for (int i = 1; i < Rate / 100; i++)
                if (Math.Abs(mix[i] - mix[i - 1]) < Math.Abs(mix[origin] - mix[(origin + n - 1) % n]))
                    origin = i;
        }
        else
        {
            for (int i = 0; i < n; i++)
                mix[i] *= Fade(i / 72.0) * Fade((n - 1 - i) / Math.Min(n * .24, Rate * .12));
        }
        double scale = 32767 * peak / mix.Max(x => Math.Abs(x));
        using (var w = new BinaryWriter(File.Open(path, FileMode.CreateNew)))
        {
            w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + 2 * n);
            w.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16);
            w.Write((short)1); w.Write((short)1); w.Write(Rate); w.Write(2 * Rate);
            w.Write((short)2); w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data")); w.Write(2 * n);
            for (int i = 0; i < n; i++)
                w.Write(checked((short)Math.Round(scale * mix[(i + origin) % n])));
        }
    }

    public static void Generate(string directory)
    {
        Directory.CreateDirectory(directory);
        if (Directory.GetFileSystemEntries(directory).Length != 0)
            throw new IOException("Choose an empty output folder.");
        for (int id = 41; id <= 60; id++)
        {
            ClockworkAudio sound;
            switch (id)
            {
                case 41: // Footstep
                    sound = new ClockworkAudio(id, 0.21);
                    sound.Tap(0, 180, .82);
                    sound.Tap(.038, 690, .39);
                    sound.Air(.012, .115, 230, 1700, .48);
                    sound.Save(Path.Combine(directory, "Footstep.wav"), 0.36);
                    break;
                case 42: // Jump
                    sound = new ClockworkAudio(id, 0.34);
                    sound.Tap(0, 290, .65);
                    sound.Ring(.019, 505, .072, .34, .009, -210);
                    sound.Air(.008, .31, 410, 3100, 1.42, .041);
                    sound.Save(Path.Combine(directory, "Jump.wav"), 0.37);
                    break;
                case 43: // Landing
                    sound = new ClockworkAudio(id, 0.39);
                    sound.Ring(0, 116, .075, .85, .002, 82);
                    sound.Tap(.005, 247, .68);
                    sound.Tap(.059, 584, .31);
                    sound.Air(0, .23, 90, 1900, 1.7);
                    sound.Save(Path.Combine(directory, "Landing.wav"), 0.43);
                    break;
                case 44: // ShuttleLoop
                    sound = new ClockworkAudio(id, 3.0);
                    sound.Bed(252, 12, 150, 950, 6, .52);
                    sound.Bed(507, 4, 620, 2550, 4, .13);
                    sound.Save(Path.Combine(directory, "ShuttleLoop.wav"), 0.24);
                    break;
                case 45: // BladeLoop
                    sound = new ClockworkAudio(id, 2.0);
                    sound.Bed(388, 14, 750, 4400, 10, .34);
                    sound.Bed(1165, 7, 1450, 3400, 3, .086);
                    sound.Save(Path.Combine(directory, "BladeLoop.wav"), 0.21);
                    break;
                case 46: // DoorLoop
                    sound = new ClockworkAudio(id, 4.0);
                    sound.Bed(224, 22, 100, 640, 7, .69);
                    sound.Bed(684, 11, 420, 2200, 5, .26);
                    sound.Save(Path.Combine(directory, "DoorLoop.wav"), 0.27);
                    break;
                case 47: // TickingLoop
                    sound = new ClockworkAudio(id, 4.0);
                    for (int k = 0; k < 8; k++)
                    {
                        double t = .035 + .5 * k;
                        sound.Tap(t, k % 2 == 0 ? 721 : 503, k % 2 == 0 ? .58 : .4);
                        sound.Tap(t + .019, 1210, .13);
                    }
                    sound.Save(Path.Combine(directory, "TickingLoop.wav"), 0.26);
                    break;
                case 48: // AmbienceLoop
                    sound = new ClockworkAudio(id, 4.0);
                    sound.Bed(208, 1, 60, 480, 12, .48);
                    sound.Bed(415, 2, 220, 1300, 8, .2);
                    sound.Bed(831, 1, 500, 2100, 5, .04);
                    sound.Save(Path.Combine(directory, "AmbienceLoop.wav"), 0.22);
                    break;
                case 49: // Freeze
                    sound = new ClockworkAudio(id, 0.72);
                    sound.Ring(0, 104, .103, .66, .006, 75);
                    sound.Ring(0, 622, .29, .36, .062);
                    sound.Ring(0, 625, .28, .27, .05);
                    sound.Air(0, .5, 860, 3600, .84, .07);
                    sound.Save(Path.Combine(directory, "Freeze.wav"), 0.32);
                    break;
                case 50: // Resume
                    sound = new ClockworkAudio(id, 0.26);
                    sound.Tap(0, 397, .74);
                    sound.Tap(.029, 832, .47);
                    sound.Ring(.023, 207, .061, .31);
                    sound.Save(Path.Combine(directory, "Resume.wav"), 0.34);
                    break;
                case 51: // Death
                    sound = new ClockworkAudio(id, 0.62);
                    sound.Ring(0, 92, .13, .9, .002, 85);
                    sound.Air(0, .37, 110, 2000, 2.15);
                    sound.Tap(.007, 315, .8);
                    sound.Tap(.072, 552, .35);
                    sound.Tap(.154, 390, .16);
                    sound.Save(Path.Combine(directory, "Death.wav"), 0.47);
                    break;
                case 52: // Restart
                    sound = new ClockworkAudio(id, 0.42);
                    sound.Tap(0, 258, .62);
                    sound.Tine(.046, 311.13, .48, .096);
                    sound.Save(Path.Combine(directory, "Restart.wav"), 0.29);
                    break;
                case 53: // RoomComplete
                    sound = new ClockworkAudio(id, 0.84);
                    sound.Tap(0, 478, .32);
                    sound.Tine(.016, 311.13, .69, .21);
                    sound.Tine(.19, 466.16, .54, .23);
                    sound.Save(Path.Combine(directory, "RoomComplete.wav"), 0.38);
                    break;
                case 54: // GameStart
                    sound = new ClockworkAudio(id, 0.95);
                    sound.Tap(0, 230, .49);
                    sound.Tap(.064, 435, .3);
                    sound.Tine(.1, 207.65, .8, .29);
                    sound.Tine(.21, 311.13, .56, .23);
                    sound.Save(Path.Combine(directory, "GameStart.wav"), 0.4);
                    break;
                case 55: // Navigate
                    sound = new ClockworkAudio(id, 0.085);
                    sound.Tap(0, 877, .38);
                    sound.Save(Path.Combine(directory, "Navigate.wav"), 0.21);
                    break;
                case 56: // Confirm
                    sound = new ClockworkAudio(id, 0.155);
                    sound.Tap(0, 488, .61);
                    sound.Tap(.023, 976, .27);
                    sound.Save(Path.Combine(directory, "Confirm.wav"), 0.29);
                    break;
                case 57: // Pause
                    sound = new ClockworkAudio(id, 0.225);
                    sound.Tap(0, 656, .6);
                    sound.Tap(.061, 328, .49);
                    sound.Ring(.049, 164, .04, .25);
                    sound.Save(Path.Combine(directory, "Pause.wav"), 0.28);
                    break;
                case 58: // Unpause
                    sound = new ClockworkAudio(id, 0.215);
                    sound.Tap(0, 328, .46);
                    sound.Tap(.048, 656, .54);
                    sound.Ring(.052, 984, .049, .14);
                    sound.Save(Path.Combine(directory, "Unpause.wav"), 0.28);
                    break;
                case 59: // Win
                    sound = new ClockworkAudio(id, 3.45);
                    sound.Tine(0, 261.63, .69, .55);
                    sound.Tine(.27, 311.13, .63, .54);
                    sound.Tine(.69, 466.16, .58, .49);
                    sound.Tine(1.08, 207.65, .72, .64);
                    sound.Tine(1.12, 392, .46, .5);
                    sound.Tine(1.67, 523.25, .41, .54);
                    sound.Save(Path.Combine(directory, "Win.wav"), 0.4);
                    break;
                case 60: // Lose
                    sound = new ClockworkAudio(id, 2.12);
                    sound.Tine(0, 311.13, .7, .39);
                    sound.Tine(.32, 261.63, .57, .39);
                    sound.Tine(.76, 174.61, .39, .4);
                    sound.Tine(.83, 233.08, .43, .43);
                    sound.Save(Path.Combine(directory, "Lose.wav"), 0.34);
                    break;
                default: throw new ArgumentOutOfRangeException("id");
            }
        }
    }
}
