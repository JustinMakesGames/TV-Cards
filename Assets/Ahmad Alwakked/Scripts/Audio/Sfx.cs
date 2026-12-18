// Alle geluidjes van het spel met hun naam. Synth maakt ze en bewaart ze.
using UnityEngine;

public static class Sfx
{
    public static AudioClip Flip { get { return Synth.Beep("flip", new float[,] { { 660, .05f } }); } }
    public static AudioClip Match { get { return Synth.Beep("match", new float[,] { { 660, .07f }, { 880, .07f }, { 1320, .1f } }); } }
    public static AudioClip Miss { get { return Synth.Beep("miss", new float[,] { { 220, .12f }, { 160, .16f } }); } }
    public static AudioClip Start { get { return Synth.Beep("win", new float[,] { { 523, .1f }, { 659, .1f }, { 784, .1f }, { 1047, .25f } }); } }
    public static AudioClip Tick { get { return Synth.Beep("tick", new float[,] { { 740, .05f } }); } }
    public static AudioClip TickFast { get { return Synth.Beep("tick2", new float[,] { { 990, .05f } }); } }
    public static AudioClip Toast { get { return Synth.Beep("toast", new float[,] { { 660, .07f }, { 880, .07f }, { 1320, .16f } }); } }
    public static AudioClip Boo { get { return Synth.Beep("boo", new float[,] { { 300, .08f }, { 200, .12f } }); } }
    public static AudioClip Eat { get { return Synth.Beep("eat", new float[,] { { 520, .05f }, { 1, .03f }, { 520, .05f }, { 1, .03f }, { 780, .1f } }); } }
    public static AudioClip Life { get { return Synth.Beep("life", new float[,] { { 660, .06f }, { 990, .1f } }); } }
    public static AudioClip MenuClick { get { return Synth.Beep("gold", new float[,] { { 1200, .04f }, { 1600, .05f } }); } }
    public static AudioClip TvOn { get { return Synth.Beep("tvon", new float[,] { { 110, .04f }, { 220, .04f }, { 440, .08f } }); } }
    public static AudioClip TvOff { get { return Synth.Beep("tvoff", new float[,] { { 440, .04f }, { 220, .06f }, { 110, .14f } }); } }
    public static AudioClip TvNoise { get { return Synth.Static("tvnoise", 0.35f); } }
    public static AudioClip Victory { get { return Synth.Victory(); } }
    public static AudioClip Sad { get { return Synth.Sad(); } }
}
