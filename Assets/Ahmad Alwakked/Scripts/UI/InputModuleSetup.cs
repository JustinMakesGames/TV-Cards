// Zorgt dat de muis en toetsen werken met het nieuwe Input System:
// geeft de InputSystemUIInputModule de standaard acties als die nog niet zijn ingesteld.
using UnityEngine;
using UnityEngine.InputSystem.UI;

[RequireComponent(typeof(InputSystemUIInputModule))]
public class InputModuleSetup : MonoBehaviour
{
    void Awake()
    {
        var module = GetComponent<InputSystemUIInputModule>();
        if (module.actionsAsset == null) module.AssignDefaultActions();
    }
}
