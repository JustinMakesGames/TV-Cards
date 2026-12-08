using TMPro;
using UnityEngine;
using UnityEngine.UI;

// A temporary card that stands for another player, used to pick who an event card targets.
public class TargetPlayerCard : BasicCardHandler, ICardHandler
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private Image colorImage;

    private StealCoinsCardHandler _source;
    private Transform _target;
    private bool _pressed;

    public void Setup(StealCoinsCardHandler source, Transform target)
    {
        _source = source;
        _target = target;

        if (target.TryGetComponent(out PlayerData data))
        {
            if (nameText) nameText.text = data.playerName;
            if (coinsText) coinsText.text = $"{data.Coins} coins";
            // Lightened so the black text stays readable on dark player colors.
            if (colorImage) colorImage.color = Color.Lerp(data.playerColor, Color.white, 0.5f);
        }
    }

    public Transform ReturnTarget()
    {
        return _target;
    }

    public override void OnPressed(Transform player)
    {
        base.OnPressed(player);
        _pressed = true;

        if (_source) _source.StealFrom(_target);
    }

    // The player backed out of choosing (the folder got closed), so put the event cards back.
    private void OnDisable()
    {
        if (!_pressed && _source) _source.CleanupTargets();
    }
}
