using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(CPUCardHandling))]
public class PlayerCardPickSystem : MonoBehaviour
{
    [SerializeField] private GameObject cursor;
    [SerializeField] private int cursorSortingOrder = 1000;
    [SerializeField] private Canvas playerCanvas;
    [SerializeField] private int pickingSortingOrder = -20;
    private int _defaultCanvasSortingOrder;
    private List<GameObject> _cards;

    private GameObject _selectedCard;
    private int _currentLocation;
    private bool _canChooseCard;

    private void Awake()
    {
        if (playerCanvas != null) _defaultCanvasSortingOrder = playerCanvas.sortingOrder;
    }

    private void ShowCursor()
    {
        if (cursor == null) return;

        cursor.SetActive(true);
        if (cursor.TryGetComponent(out Canvas cursorCanvas))
        {
            cursorCanvas.overrideSorting = true;
            cursorCanvas.sortingOrder = cursorSortingOrder;
        }
    }

    public void SetCards(List<GameObject> cards, GameObject startCard = null)
    {
        _currentLocation = startCard != null ? Mathf.Max(0, cards.IndexOf(startCard)) : 0;
        _cards = cards;
        _canChooseCard = true;
        if (playerCanvas != null) playerCanvas.sortingOrder = pickingSortingOrder;
        ShowCursor();
        HandleCardSelectionMovement(true);

        if (TryGetComponent(out PlayerOrCPUChecker playerOrCPUChecker))
        {
            HandleCPU(playerOrCPUChecker);
        }

    }

    public bool CanChooseCard => _canChooseCard;

    public List<GameObject> ReturnCards()
    {
        return _cards;
    }

    public int ReturnCurrentLocation()
    {
        return _currentLocation;
    }

    public void DehoverCards()
    {
    }

    public void ResetCards(List<GameObject> cards)
    {
        _cards = cards;
        if (cards.Count == 0) return;

        int index = cards.IndexOf(_selectedCard);
        bool selectedCardWasTaken = index < 0;

        if (!selectedCardWasTaken) _currentLocation = index;
        else if (_currentLocation >= cards.Count) _currentLocation = cards.Count - 1;

        HandleCardSelectionMovement(selectedCardWasTaken);
    }

    private void HandleCPU(PlayerOrCPUChecker playerOrCPUChecker)
    {
        if (playerOrCPUChecker.PlayerOrCPU() == PlayerOrCPU.CPU)
        {
            if (TryGetComponent(out CPUCardHandling cpuCardHandling))
            {
                cpuCardHandling.StartCardPicking();
            }
        }
    }

    public void MoveForCards(InputAction.CallbackContext context) 
    {

        if (!context.performed || !_canChooseCard || IsCPU()) return;
        print(context.ReadValue<Vector2>().x);

        Vector2 direction = context.ReadValue<Vector2>();
        if (Mathf.Abs(direction.y) > Mathf.Abs(direction.x)) return;

        float movement = direction.x;
        if (movement > 0)
        {
            HandleMovement(1);
        }

        else if (movement < 0)
        {
            HandleMovement(-1);
        }
        
    }

    public void HandleMovement(int direction)
    {
        if (!_canChooseCard) return;

        HandleDehover();
        _currentLocation += direction;
        HandleCardSelectionMovement(true);
    }

    private void HandleDehover()
    {
        if (_selectedCard != null && _selectedCard.TryGetComponent(out ICardHandler cardHandler))
        {
            cardHandler.OnDehovered();
        }
    }

    public void PressCard(InputAction.CallbackContext context)
    {
        if (!context.started || !_canChooseCard || IsCPU()) return;

        SelectCard();
        
    }

    public void GoBack(InputAction.CallbackContext context)
    {
        if (!context.performed || !_canChooseCard) return;
        if (TryGetComponent(out PlayerOrCPUChecker playerOrCPUChecker) && playerOrCPUChecker.PlayerOrCPU() == PlayerOrCPU.CPU) return;

        if (ShopHandler.Instance && ShopHandler.Instance.IsOpen)
        {
            HandleDehover();
            DisableCardPicking();
            ShopHandler.Instance.CancelShop();
            return;
        }

        if (!TryGetComponent(out PlayerTurnHandling playerTurnHandling) || !playerTurnHandling.CanGoBack()) return;

        HandleDehover();
        DisableCardPicking();
        playerTurnHandling.GoBackToOptions();
    }

    public void SelectCard()
    {
        if (!_canChooseCard || _selectedCard == null) return;

        if (_selectedCard.TryGetComponent(out ICardHandler cardHandler))
        {
            DisableCardPicking();
            cardHandler.OnPressed(transform);
        }
    }

    private void HandleCardSelectionMovement(bool onHover)
    {
        HandleCardOutOfIndex();


        _selectedCard = _cards[_currentLocation];
        RebuildCardLayout();
        UpdateCursorPosition();

        if (onHover && _selectedCard.TryGetComponent(out ICardHandler cardHandler))
        {
            cardHandler.OnHovered();
        }

    }

    private void HandleCardOutOfIndex()
    {
        if (_currentLocation < 0)
        {
            _currentLocation = _cards.Count - 1;
        }

        else if (_currentLocation >= _cards.Count)
        {
            _currentLocation = 0;
        }
    }

    private void LateUpdate()
    {
        if (_canChooseCard) UpdateCursorPosition();
    }

    private void RebuildCardLayout()
    {
        if (_selectedCard.transform.parent is RectTransform parent)
        {
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(parent);
        }
    }

    private void UpdateCursorPosition()
    {
        if (cursor == null || _selectedCard == null) return;
        cursor.transform.position = ReturnCursorPosition();
    }

    private Vector3 ReturnCursorPosition()
    {
        Vector3[] corners = new Vector3[4];

        if (_selectedCard.TryGetComponent(out RectTransform rectTransform))
        {
            rectTransform.GetWorldCorners(corners);
            return corners[1];
        }

        return _selectedCard.transform.position;
    }

    private bool IsCPU()
    {
        return TryGetComponent(out PlayerOrCPUChecker playerOrCPUChecker) && playerOrCPUChecker.PlayerOrCPU() == PlayerOrCPU.CPU;
    }

    private void DisableCardPicking()
    {
        _canChooseCard = false;
        cursor?.SetActive(false);
        if (playerCanvas != null) playerCanvas.sortingOrder = _defaultCanvasSortingOrder;

    }
    


}
