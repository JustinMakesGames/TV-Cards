// 8-bit geluid en muziek, zelf gemaakt in code (zoals in de web-versie).
// De klanken worden één keer gemaakt en daarna bewaard (cache).
using System.Collections.Generic;
using UnityEngine;

public static class Synth
{
    const int SR = 44100;
    static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    static float Midi(int n) { return 440f * Mathf.Pow(2f, (n - 69) / 12f); }

    static float Wave(string type, float phase)
    {
        float p = phase - Mathf.Floor(phase);
        switch (type)
        {
            case "square": return p < 0.5f ? 1f : -1f;
            case "triangle": return 1f - 4f * Mathf.Abs(p - 0.5f);
            case "saw": return 2f * p - 1f;
            default: return Mathf.Sin(p * Mathf.PI * 2f);
        }
    }

    // tel een toon op bij een buffer (met kort uitsterven)
    static void AddTone(float[] buf, float freq, float start, float dur, string type, float vol, bool exp)
    {
        int s0 = Mathf.Max(0, (int)(start * SR));
        int n = (int)(dur * SR);
        for (int i = 0; i < n && s0 + i < buf.Length; i++)
        {
            float t = (float)i / SR;
            float env = exp ? Mathf.Pow(0.001f / vol, t / dur) : (t < dur * 0.75f ? 1f : 1f - (t - dur * 0.75f) / (dur * 0.25f));
            buf[s0 + i] += Wave(type, freq * t) * vol * env;
        }
    }

    static void AddHat(float[] buf, float start, float vol)
    {
        int s0 = (int)(start * SR), n = (int)(0.04f * SR);
        float prev = 0f;
        for (int i = 0; i < n && s0 + i < buf.Length; i++)
        {
            float w = Random.value * 2f - 1f;
            float hp = w - prev; prev = w;              // simpele highpass
            buf[s0 + i] += hp * vol * (1f - (float)i / n);
        }
    }

    static AudioClip Make(string name, float[] buf)
    {
        var clip = AudioClip.Create(name, buf.Length, 1, SR, false);
        clip.SetData(buf, 0);
        return clip;
    }

    // korte piepjes: lijst van (frequentie, duur)
    public static AudioClip Beep(string name, float[,] notes)
    {
        if (cache.TryGetValue(name, out var c)) return c;
        float total = 0f;
        for (int i = 0; i < notes.GetLength(0); i++) total += notes[i, 1];
        var buf = new float[(int)((total + 0.05f) * SR)];
        float t = 0f;
        for (int i = 0; i < notes.GetLength(0); i++)
        {
            if (notes[i, 0] >= 20f) AddTone(buf, notes[i, 0], t, notes[i, 1], "square", 0.12f, true);   // lager = stilte
            t += notes[i, 1];
        }
        return cache[name] = Make(name, buf);
    }

    // ruis van een TV die aan- of uitgaat (hoge tonen, wordt snel zachter)
    public static AudioClip Static(string name, float seconds)
    {
        if (cache.TryGetValue(name, out var c)) return c;
        var buf = new float[(int)(seconds * SR)];
        float prev = 0f;
        for (int i = 0; i < buf.Length; i++)
        {
            float w = Random.value * 2f - 1f;
            float hp = w - prev; prev = w;
            buf[i] = hp * 0.25f * Mathf.Pow(0.02f, (float)i / buf.Length);
        }
        return cache[name] = Make(name, buf);
    }

    static readonly Dictionary<char, int[][]> SEC = new Dictionary<char, int[][]>
    {
        {'A', new[]{ new[]{69,72,76,72,74,77,81,77,76,72,69,72,71,74,76,0,69,72,76,79,81,79,77,76,74,77,76,74,72,71,69,0},
                     new[]{45,45,45,45,41,41,41,41,48,48,48,48,43,43,43,43}}},
        {'B', new[]{ new[]{76,0,76,74,72,74,76,79,77,0,77,76,74,72,74,0,72,0,72,71,69,71,72,76,74,0,74,72,71,69,71,0},
                     new[]{41,41,41,41,43,43,43,43,45,45,45,45,40,40,40,40}}},
        {'C', new[]{ new[]{81,79,77,79,81,0,84,0,83,81,79,81,83,0,86,0,84,83,81,79,77,76,74,72,71,72,74,76,80,0,0,0},
                     new[]{41,41,43,43,45,45,40,40,41,41,43,43,45,45,40,40}}},
        {'D', new[]{ new[]{69,0,0,72,0,0,76,0,74,0,0,77,0,0,81,0,79,0,0,76,0,0,72,0,71,0,74,0,68,0,0,0},
                     new[]{45,45,45,45,41,41,41,41,43,43,43,43,40,40,40,40}}},
    };

    // de achtergrondmuziek: secties A B A C B D C A
    public static AudioClip Music()
    {
        if (cache.TryGetValue("music", out var c)) return c;
        const string SONG = "ABACBDCA";
        const float st = 0.18f;
        int steps = SONG.Length * 32;
        var buf = new float[(int)(steps * st * SR)];
        for (int step = 0; step < steps; step++)
        {
            var sec = SEC[SONG[step / 32]];
            int k = step % 32;
            float t = step * st;
            if (sec[0][k] != 0) AddTone(buf, Midi(sec[0][k]), t, st * 0.9f, "square", 0.035f, true);
            if (k % 2 == 0) AddTone(buf, Midi(sec[1][k >> 1]), t, st * 1.8f, "triangle", 0.08f, true);
            if (k % 4 == 2) AddHat(buf, t, 0.05f);
            if (k % 8 == 0) AddTone(buf, Midi(33), t, 0.12f, "triangle", 0.12f, true);
        }
        return cache["music"] = Make("music", buf);
    }

    // overwinningsmuziekje
    public static AudioClip Victory()
    {
        if (cache.TryGetValue("victory", out var c)) return c;
        const float B = 0.13f;
        var buf = new float[(int)(33 * B * SR)];
        var N = new Dictionary<string, float>{{"G4",392},{"C5",523},{"E5",659},{"G5",784},{"A4",440},{"F5",698},{"A5",880},
            {"B4",494},{"D5",587},{"B5",988},{"C6",1047},{"C3",131},{"G3",196},{"F3",175},{"C4",262}};
        object[,] mel = {{"G4",0,1},{"C5",1,1},{"E5",2,1},{"G5",3,2},{"E5",5,1},{"G5",6,3},{"A4",9,1},{"C5",10,1},{"F5",11,1},
            {"A5",12,2},{"F5",14,1},{"A5",15,3},{"B4",18,1},{"D5",19,1},{"G5",20,1},{"B5",21,2},{"B5",23,1},{"B5",24,1},{"B5",25,1},{"C6",26,6}};
        for (int i = 0; i < mel.GetLength(0); i++)
            AddTone(buf, N[(string)mel[i, 0]], (int)mel[i, 1] * B, (int)mel[i, 2] * B, "square", 0.06f, false);
        object[,] bass = {{"C3",0,3},{"G3",3,3},{"C3",6,3},{"F3",9,3},{"C4",12,3},{"F3",15,3},{"G3",18,3},{"G3",21,2},{"G3",23,3},{"C3",26,6}};
        for (int i = 0; i < bass.GetLength(0); i++)
            AddTone(buf, N[(string)bass[i, 0]], (int)bass[i, 1] * B, (int)bass[i, 2] * B, "triangle", 0.14f, false);
        for (int i = 0; i < 26; i++) AddHat(buf, i * B, i % 2 == 0 ? 0.06f : 0.03f);
        return cache["victory"] = Make("victory", buf);
    }

    // droevig 'wah-wah-waaah' bij game over
    public static AudioClip Sad()
    {
        if (cache.TryGetValue("sad", out var c)) return c;
        var buf = new float[(int)(2.0f * SR)];
        float[] f = { 392, 370, 349, 330 };
        float[] d = { 0.28f, 0.28f, 0.28f, 0.9f };
        float t = 0f;
        for (int i = 0; i < 4; i++)
        {
            if (i < 3) AddTone(buf, f[i], t, d[i], "triangle", 0.12f, false);
            else
            {
                int s0 = (int)(t * SR), n = (int)(d[i] * SR); float ph = 0f;
                for (int j = 0; j < n && s0 + j < buf.Length; j++)
                {
                    float tt = (float)j / SR;
                    float fr = Mathf.Lerp(f[i], f[i] * 0.75f, tt / d[i]) + Mathf.Sin(tt * 7f * Mathf.PI * 2f) * 8f;
                    ph += fr / SR;
                    float env = tt < d[i] * 0.7f ? 1f : 1f - (tt - d[i] * 0.7f) / (d[i] * 0.3f);
                    buf[s0 + j] += Wave("saw", ph) * 0.1f * env;
                }
            }
            t += d[i] + 0.04f;
        }
        return cache["sad"] = Make("sad", buf);
    }
}
