// Zwevende stofdeeltjes voor het hoofdmenu. Getekend op een klein pixel-doek (480x270) dat 4x wordt vergroot.
using UnityEngine;
using UnityEngine.UI;

public class MenuParticles : MonoBehaviour
{
    [SerializeField] RawImage output;
    [SerializeField] int count = 46;

    const int Width = 480, Height = 270;

    class Particle { public float x, y, speed, phase; public bool gold; }

    PixelLayer layer;
    Particle[] particles;

    void Awake()
    {
        layer = new PixelLayer(Width, Height);
        output.texture = layer.tex;
        output.color = Color.white;
        particles = new Particle[count];
        for (int i = 0; i < count; i++)
            particles[i] = new Particle { x = Random.value * Width, y = Random.value * Height, speed = .05f + Random.value * .15f, phase = Random.value * 6f, gold = Random.value < .25f };
    }

    void Update()
    {
        layer.Clear();
        var gold = PixelLayer.Hex("#ffcf4a");
        var lilac = PixelLayer.Hex("#d8ccf4");
        float dt = Time.unscaledDeltaTime;
        foreach (var p in particles)
        {
            p.phase += 3f * dt;
            p.y -= p.speed * 60f * dt;
            if (p.y < 0) { p.y = Height; p.x = Random.value * Width; }
            float a = (Mathf.Sin(p.phase) + 1f) / 2f;
            if (a < .25f) continue;
            Color32 baseColor = p.gold ? gold : lilac;
            var c = new Color32(baseColor.r, baseColor.g, baseColor.b, (byte)(a * .85f * 255f));
            int x = (int)p.x, y = (int)p.y;
            layer.Set(x, y, c);
            if (a > .8f) { layer.Set(x - 1, y, c); layer.Set(x + 1, y, c); layer.Set(x, y - 1, c); layer.Set(x, y + 1, c); }
        }
        layer.Apply();
    }
}
