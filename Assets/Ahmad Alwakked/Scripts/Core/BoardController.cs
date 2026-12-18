// Het kaartenbord: maakt de kaarten van het level (uit Card.prefab) en legt ze in een raster.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BoardController : MonoBehaviour
{
    const float Spacing = 14f;
    const float MaxCardSize = 320f;

    [SerializeField] CardMemoryAssets assets;
    [SerializeField] CardView cardPrefab;
    [SerializeField] RectTransform playfield;   // het vak waarin het bord past
    [SerializeField] RectTransform tray;        // donker bakje achter de kaarten
    [SerializeField] RectTransform gridArea;    // hierin liggen de kaarten
    [SerializeField] GridLayoutGroup grid;

    readonly List<CardView> cards = new List<CardView>();

    public event Action<CardView> CardClicked;

    // Bouwt het bord met de kaarten in deze volgorde.
    public void Build(IList<CharacterData> deck, int backIndex)
    {
        Clear();
        int cols = LevelRules.Columns(deck.Count), rows = deck.Count / cols;
        // zelfde berekening als de web-versie
        float w = playfield.rect.width - 76, h = playfield.rect.height - 72;
        float size = Mathf.Floor(Mathf.Min((w - Spacing * (cols - 1)) / cols, (h - Spacing * (rows - 1)) / rows, MaxCardSize));
        grid.constraintCount = cols;
        grid.cellSize = new Vector2(size, size);
        tray.sizeDelta = new Vector2(cols * size + (cols - 1) * Spacing + 40, rows * size + (rows - 1) * Spacing + 40);

        var normal = assets.Back(backIndex, false);
        var hover = assets.Back(backIndex, true);
        var turn = assets.TurnFrames(backIndex);
        for (int i = 0; i < deck.Count; i++)
        {
            var card = Instantiate(cardPrefab, gridArea);
            card.name = "Card" + i;
            card.Setup(deck[i], normal, hover, turn, i * 0.37f);
            card.Clicked += c => CardClicked?.Invoke(c);
            cards.Add(card);
        }
    }

    public void Clear()
    {
        foreach (var c in cards)
        {
            if (c == null) continue;
            c.gameObject.SetActive(false);   // meteen uit het raster, vernietigen gebeurt pas aan het eind van de frame
            Destroy(c.gameObject);
        }
        cards.Clear();
    }
}
