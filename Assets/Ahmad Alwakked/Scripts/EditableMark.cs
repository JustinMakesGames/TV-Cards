// Onthoudt hoe een stukje van het bewerkbare Canvas er oorspronkelijk uitzag.
// Zo weet de game welk plaatje of welke tekst jij in de scene hebt veranderd.
using UnityEngine;

public class EditableMark : MonoBehaviour
{
    public Sprite origSprite;
    public string origText;
}
