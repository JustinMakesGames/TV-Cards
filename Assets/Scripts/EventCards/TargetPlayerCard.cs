using TMPro;
using UnityEngine;
using UnityEngine.UI;

// A temporary card that stands for another player, used to pick who an event card targets.
public class TargetPlayerCard : BasicCardHandler, ICardHandler
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private Image colorImage;

    private TargetEventCardHandler _source;
    private Transform _user;
    private Transform _target;
    private bool _pressed;

    public void Setup(TargetEventCardHandler source, Transform user, Transform target)
    {
        _source = source;
        _user = user;
        _target = target;

        if (target.TryGetComponent(out PlayerData data))
        {
            if (nameText) nameText.text = data.playerName;
            if (coinsText) coinsText.text = source.ReturnTargetInfo(user, target);
            // Lightened so the black text stays readable on dark player colors.
            if (colorImage) colorImage.color = Color.Lerp(data.playerColor, Color.white, 0.5f);
        }
    }

    public int ReturnScore()
    {
        return _source && _user && _target ? _source.ReturnTargetScore(_user, _target) : 0;
    }

    public override void OnPressed(Transform player)
    {
        base.OnPressed(player);
        _pressed = true;

        if (_source) _source.ChooseTarget(_target);
    }

    // The player backed out of choosing (the folder got closed), so put the event cards back.
    private void OnDisable()
    {
        if (!_pressed && _source) _source.CleanupTargets();
    }
}
