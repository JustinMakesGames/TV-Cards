// De wereld rond de kaarten: de lucht (SkyAnimator), de crypte met de muis (CryptAnimator)
// en het hartje dat wegrent. Vangt de speler het hartje, dan krijgt hij een leven erbij.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WorldController : MonoBehaviour
{
    const int P = 5;   // 1 pixel van de grond = 5 schermpixels

    [SerializeField] CardMemoryAssets assets;
    [SerializeField] AudioManager audioManager;
    [SerializeField] HudView hud;
    [SerializeField] RawImage skyLayerImage;      // laag met sterren, wind en sneeuw
    [SerializeField] RawImage floorImage;         // de crypte
    [SerializeField] RectTransform floorRect;     // hierin rent het hartje
    [SerializeField] RectTransform flyLayer;      // hierover vliegt het gevangen hartje naar de levens
    [SerializeField] HeartRunnerView runnerPrefab;
    [SerializeField] FloatingText floatingTextPrefab;

    class Runner
    {
        public HeartRunnerView view;
        public float x, speed, velocity, size, life, ghost;
        public int dir;
        public bool near;
    }

    WorldData data;
    SkyAnimator sky;
    CryptAnimator crypt;
    readonly MouseState mouse = new MouseState();
    Runner runner;
    float spawnTimer;
    int level = 1, lives = LevelRules.MaxLives;
    bool ready;

    // Een badge is verdiend (id van de badge).
    public event Action<string> BadgeEarned;
    // Een gevangen hartje is bij de levens aangekomen.
    public event Action LifeGained;

    void Awake()
    {
        if (assets.worldData == null || assets.floorTexture == null)
        {
            Debug.LogWarning("Card Memory: world-bestanden ontbreken in CardMemoryAssets");
            return;
        }
        Color32[] floorPixels;
        try { floorPixels = assets.floorTexture.GetPixels32(); }
        catch (UnityException)
        {
            Debug.LogWarning("Card Memory: floor.png is niet leesbaar. Zet 'Read/Write' aan in de import-instellingen.");
            return;
        }
        data = WorldData.Parse(assets.worldData.text);
        var skyLayer = new PixelLayer(data.SkyWidth, data.SkyHeight);
        var floorLayer = new PixelLayer(data.FloorWidth, data.FloorHeight);
        skyLayerImage.texture = skyLayer.tex;
        skyLayerImage.color = Color.white;
        floorImage.texture = floorLayer.tex;
        sky = new SkyAnimator(data, skyLayer);
        crypt = new CryptAnimator(data, floorLayer, floorPixels);
        ready = true;
    }

    // Elke frame aangeroepen door MemoryGame.
    public void Tick(float dt, bool playing, int currentLevel, int currentLives)
    {
        if (!ready) return;
        level = currentLevel;
        lives = currentLives;
        float nowMs = Time.time * 1000f;   // milliseconden, zoals in JavaScript
        UpdateMouseAndHeart(dt);
        spawnTimer += dt;
        if (spawnTimer >= 1f)
        {
            spawnTimer = 0f;
            if (playing && runner == null && lives < LevelRules.MaxLives && UnityEngine.Random.value < HeartChance()) SpawnHeart();
        }
        crypt.Draw(nowMs, dt, mouse);
        sky.Draw(dt, nowMs);
    }

    void UpdateMouseAndHeart(float dt)
    {
        if (mouse.EatTime > 0) { mouse.EatTime -= dt; return; }
        if (runner != null && !(runner.ghost > 0))
        {
            // de muis rent achter het hartje aan
            mouse.Chasing = true;
            float target = (runner.x + runner.size / 2f) / P - 8f;
            mouse.Dir = target < mouse.X ? -1 : 1;
            mouse.X += mouse.Dir * Mathf.Min(150f / P * dt, Mathf.Abs(target - mouse.X));
            mouse.X = Mathf.Clamp(mouse.X, 3, data.FloorWidth - 20);
            MoveHeart(dt);
            return;
        }
        // de muis loopt heen en weer
        mouse.Chasing = runner != null;
        mouse.X += mouse.Dir * (runner != null ? 150f / P : 22f) * dt;
        if (mouse.X > data.FloorWidth - 20) { mouse.X = data.FloorWidth - 20; mouse.Dir = -1; }
        if (mouse.X < 3) { mouse.X = 3; mouse.Dir = 1; }
        if (runner != null) MoveHeart(dt);
    }

    // ---------- het hartje ----------
    float HeartChance() { return Mathf.Max(.012f, .04f - (LevelRules.HeartLevel(level) - 1) * .007f); }

    void SpawnHeart()
    {
        int hl = LevelRules.HeartLevel(level);
        float size = Mathf.Max(24, 50 - (hl - 1) * 6);
        float floorWidth = floorRect.rect.width;
        var view = Instantiate(runnerPrefab, floorRect);
        view.Rect.sizeDelta = new Vector2(size, size);
        view.Image.sprite = assets.runHeart;
        view.Image.color = Color.white;
        view.Clicked += OnHeartClicked;
        float mouseScreenX = (mouse.X + 8) * P;
        runner = new Runner
        {
            view = view, size = size,
            x = mouseScreenX < floorWidth / 2 ? floorWidth * .75f : floorWidth * .15f,
            dir = UnityEngine.Random.value < .5f ? -1 : 1,
            speed = 60 + (hl - 1) * 40,
            life = Mathf.Max(4, 10 - (hl - 1) * 1.5f),
        };
        PlaceHeart(0f);
    }

    void PlaceHeart(float extraUp)
    {
        var r = runner;
        float y = (data.TunnelAt(Mathf.RoundToInt((r.x + r.size / 2f) / P)) + 5) * P - r.size - extraUp;
        float hop = Mathf.Abs(Mathf.Sin(Time.time * (r.velocity > 5 ? 20f : 4f))) * 6f;   // huppelen
        r.view.Rect.anchoredPosition = new Vector2(r.x, -(y - hop));
    }

    void OnHeartClicked()
    {
        if (runner == null || runner.ghost > 0) return;
        CatchHeart("Got it! +1 life", false);
        BadgeEarned?.Invoke("catch");
    }

    void MoveHeart(float dt)
    {
        var r = runner;
        float floorWidth = floorRect.rect.width, mouseScreenX = (mouse.X + 8) * P;
        float heartCenter = r.x + r.size / 2f, distance = Mathf.Abs(heartCenter - mouseScreenX);
        r.life -= dt;
        if (r.ghost > 0)
        {
            r.ghost -= dt;
            if (r.ghost <= 0) { r.view.Image.sprite = assets.runHeart; r.view.Image.color = Color.white; r.near = false; }
            PlaceHeart(14);
            if (r.life <= 0) HeartGone();
            return;
        }
        if (distance < 230 && !r.near)
        {
            r.near = true;
            if (UnityEngine.Random.value < Mathf.Min(.7f, .25f + (level - 1) * .1f))
            {
                // soms wordt het hartje een spookje
                r.ghost = 1.8f;
                r.view.Image.sprite = assets.runHeartGhost;
                r.view.Image.color = new Color(1, 1, 1, .35f);
                BadgeEarned?.Invoke("ghost");
                ShowFloatingText("Boo!", r.x);
                audioManager.PlaySfx(Sfx.Boo);
                return;
            }
        }
        if (distance >= 260) r.near = false;
        if (distance < 230)
        {
            r.dir = heartCenter < mouseScreenX ? -1 : 1;
            r.velocity = Mathf.Min(r.speed * 1.7f, r.velocity + r.speed * 4 * dt);
        }
        else r.velocity = Mathf.Max(0, r.velocity - r.speed * 2 * dt);
        r.x += r.dir * r.velocity * dt;
        r.x = Mathf.Clamp(r.x, 0, floorWidth - r.size);
        PlaceHeart(0);
        if (distance < r.size / 2 + 14) { CatchHeart("Yum! +1 life", true); BadgeEarned?.Invoke("mouse"); return; }
        if (r.life <= 0) HeartGone();
    }

    void HeartGone()
    {
        ShowFloatingText("Gone!", runner.x);
        Destroy(runner.view.gameObject);
        runner = null;
    }

    void CatchHeart(string message, bool eatenByMouse)
    {
        if (runner == null) return;
        var r = runner;
        runner = null;
        if (eatenByMouse) { mouse.EatTime = .6f; audioManager.PlaySfx(Sfx.Eat); }
        else audioManager.PlaySfx(Sfx.Life);
        ShowFloatingText(message, r.x);
        if (lives < LevelRules.MaxLives) StartCoroutine(FlyHeart(r.view.Rect));
        else Destroy(r.view.gameObject);
    }

    // het hartje vliegt naar de levens bovenin
    IEnumerator FlyHeart(RectTransform from)
    {
        from.GetComponent<Image>().raycastTarget = false;
        from.SetParent(flyLayer, true);
        var target = hud.HeartSlot(lives);
        Vector3 start = from.position;
        Vector2 startSize = from.sizeDelta;
        for (float t = 0; t < .7f; t += Time.deltaTime)
        {
            if (from == null) yield break;
            float k = Mathf.SmoothStep(0, 1, t / .7f);
            from.position = Vector3.Lerp(start, target.position, k);
            from.sizeDelta = Vector2.Lerp(startSize, target.sizeDelta, k);
            yield return null;
        }
        if (from != null) Destroy(from.gameObject);
        LifeGained?.Invoke();
    }

    void ShowFloatingText(string message, float x)
    {
        var text = Instantiate(floatingTextPrefab, floorRect);
        ((RectTransform)text.transform).anchoredPosition = new Vector2(Mathf.Max(0, x), -floorRect.rect.height * .3f);
        text.Play(message);
    }

    // Haalt het rennende hartje weg (bij een nieuw level).
    public void ClearRunner()
    {
        if (runner != null && runner.view != null) Destroy(runner.view.gameObject);
        runner = null;
    }
}
