// Tekstje dat omhoog zweeft en vervaagt ("Got it! +1 life", "Boo!"). Ruimt zichzelf op.
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class FloatingText : MonoBehaviour
{
    public void Play(string message)
    {
        var label = GetComponent<Text>();
        label.text = message;
        StartCoroutine(Float(label));
    }

    IEnumerator Float(Text label)
    {
        var rt = label.rectTransform;
        Vector2 start = rt.anchoredPosition;
        Color c = label.color;
        for (float k = 0; k < 1.2f; k += Time.deltaTime)
        {
            rt.anchoredPosition = start + new Vector2(0, k * 40);
            label.color = new Color(c.r, c.g, c.b, 1f - Mathf.Max(0, k - .6f) / .6f);
            yield return null;
        }
        Destroy(gameObject);
    }
}
