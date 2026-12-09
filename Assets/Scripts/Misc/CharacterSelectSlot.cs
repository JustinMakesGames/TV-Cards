using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UIImage = UnityEngine.UI.Image;

public class CharacterSelectSlot : MonoBehaviour
{
    [SerializeField] private PlayerUISelectionHandler selectionHandler;
    [SerializeField] private RectTransform cursor;
    [SerializeField] private int cursorCorner = 1;
    [SerializeField] private GameObject joinPrompt;
    [SerializeField] private GameObject joinedContent;
    [SerializeField] private UIImage portrait;
    [SerializeField] private TMP_Text characterName;
    [SerializeField] private string noCharacterText = "CHOOSING...";

    public InputDevice Device { get; private set; }
    public int Choice { get; private set; } = -1;
    public int JoinedFrame { get; private set; } = -1;
    public bool Joined => Device != null;
    public bool HasChosen => Choice >= 0;

    public GameObject HoveredObject
    {
        get
        {
            GameObject[,] grid = selectionHandler.PossibleGameObjects;
            Vector2Int coordinates = selectionHandler.Coordinates;
            return grid == null ? null : grid[coordinates.x, coordinates.y];
        }
    }

    public void Join(InputDevice device, GameObject[,] grid)
    {
        Device = device;
        JoinedFrame = Time.frameCount;
        joinPrompt.SetActive(false);
        joinedContent.SetActive(true);
        ClearChoice();
        selectionHandler.SetPossibleGameObjects(grid);
        PlaceCursor();
    }

    public void Leave()
    {
        Device = null;
        Choice = -1;
        joinPrompt.SetActive(true);
        joinedContent.SetActive(false);
        cursor.gameObject.SetActive(false);
    }

    public void Move(int direction)
    {
        selectionHandler.Move(new Vector2Int(direction, 0));
        PlaceCursor();
    }

    public void Choose(int index, GameObject option)
    {
        Choice = index;

        if (option.TryGetComponent(out UIImage optionImage))
        {
            portrait.sprite = optionImage.sprite;
            portrait.color = optionImage.color;
        }
        portrait.gameObject.SetActive(true);

        TMP_Text optionText = option.GetComponentInChildren<TMP_Text>();
        characterName.text = optionText != null ? optionText.text : option.name;
    }

    public void ClearChoice()
    {
        Choice = -1;
        portrait.gameObject.SetActive(false);
        characterName.text = noCharacterText;
    }

    private void PlaceCursor()
    {
        GameObject hovered = HoveredObject;
        if (hovered == null || !hovered.TryGetComponent(out RectTransform target)) return;

        Vector3[] corners = new Vector3[4];
        target.GetWorldCorners(corners);
        cursor.position = corners[cursorCorner];
    }
}
