// Geeft tekst een kleurverloop van boven naar onder (bijvoorbeeld licht goud naar donker goud).
// Zet dit component VOOR de Outline/Shadow op hetzelfde object, anders krijgt de rand ook het verloop.
using UnityEngine;
using UnityEngine.UI;

public class TextGradient : BaseMeshEffect
{
    [SerializeField] Color top = Color.white;
    [SerializeField] Color bottom = Color.gray;

    public void SetColors(Color topColor, Color bottomColor)
    {
        top = topColor;
        bottom = bottomColor;
        if (graphic != null) graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount == 0) return;
        // elke letter is een vlakje van 4 punten: linksboven, rechtsboven, rechtsonder, linksonder
        for (int i = 0; i + 3 < vh.currentVertCount; i += 4)
        {
            Paint(vh, i, top);
            Paint(vh, i + 1, top);
            Paint(vh, i + 2, bottom);
            Paint(vh, i + 3, bottom);
        }
    }

    static void Paint(VertexHelper vh, int index, Color color)
    {
        UIVertex v = new UIVertex();
        vh.PopulateUIVertex(ref v, index);
        v.color = color;
        vh.SetUIVertex(v, index);
    }
}
