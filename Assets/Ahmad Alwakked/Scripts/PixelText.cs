// Houdt tekst met het pixel-lettertype scherp: geen nep-vet (dat maakt pixels wazig).
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class PixelText : MonoBehaviour
{
    void LateUpdate()
    {
        var t = GetComponent<Text>();
        if (t.font != null && t.font.name == "CardMemoryPixel" && t.fontStyle != FontStyle.Normal) t.fontStyle = FontStyle.Normal;
        enabled = false;
    }
}
