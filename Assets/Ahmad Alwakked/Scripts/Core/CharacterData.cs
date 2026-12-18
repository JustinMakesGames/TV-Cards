// Gegevens van één figuur (kaart): naam, rustplaatjes en aanval-animaties.
using System;
using UnityEngine;

[Serializable]
public class SpriteList
{
    public Sprite[] frames;
}

[Serializable]
public class CharacterData
{
    public string key;            // bijvoorbeeld "zeus" (mapnaam in Art/Characters)
    public string displayName;    // bijvoorbeeld "Zeus"
    public Sprite[] idle;
    public SpriteList[] attacks;  // een figuur kan meerdere aanvallen hebben

    // Kies een willekeurige aanval, of null als de figuur er geen heeft.
    public Sprite[] RandomAttack()
    {
        if (attacks == null || attacks.Length == 0) return null;
        return attacks[UnityEngine.Random.Range(0, attacks.Length)].frames;
    }
}
