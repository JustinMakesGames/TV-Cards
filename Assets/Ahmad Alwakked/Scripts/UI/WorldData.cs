// Leest Data/world.txt: maten van de lucht en de grond, de gang van de muis, sterren, kaarsjes en vleermuizen.
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class WorldData
{
    public int FloorWidth, FloorHeight;   // grond in pixels (255 x 46)
    public int SkyWidth, SkyHeight;       // lucht in pixels (318 x 169)
    public int[] TunnelY;                 // hoogte van de muizengang per x
    public List<float[]> Stars, Sparkles; // x, y, fase (en bij sterren: groot ja/nee)
    public List<int[]> Candles;           // x, y
    public List<float[]> BatHomes;        // x, y

    public static WorldData Parse(string text)
    {
        var lines = text.Replace("\r", "").Split('\n');
        var head = lines[0].Split(' ');
        var d = new WorldData
        {
            FloorWidth = int.Parse(head[0]), FloorHeight = int.Parse(head[1]),
            SkyWidth = int.Parse(head[2]), SkyHeight = int.Parse(head[3]),
        };
        var tunnel = lines[1].Split(' ');
        d.TunnelY = new int[tunnel.Length];
        for (int i = 0; i < tunnel.Length; i++) d.TunnelY[i] = int.Parse(tunnel[i]);
        d.Stars = ParseList(lines[2]);
        d.Sparkles = ParseList(lines[3]);
        d.Candles = new List<int[]>();
        foreach (var c in ParseList(lines[4])) d.Candles.Add(new[] { (int)c[0], (int)c[1] });
        d.BatHomes = ParseList(lines[5]);
        return d;
    }

    // Hoogte van de gang op plek x (x wordt binnen de grond gehouden).
    public int TunnelAt(int x) { return TunnelY[Mathf.Clamp(x, 0, TunnelY.Length - 1)]; }

    static List<float[]> ParseList(string line)
    {
        var list = new List<float[]>();
        if (string.IsNullOrEmpty(line)) return list;
        foreach (var item in line.Split(';'))
        {
            var p = item.Trim().Split(' ');
            var v = new float[p.Length];
            for (int i = 0; i < p.Length; i++) v[i] = float.Parse(p[i], CultureInfo.InvariantCulture);
            list.Add(v);
        }
        return list;
    }
}
