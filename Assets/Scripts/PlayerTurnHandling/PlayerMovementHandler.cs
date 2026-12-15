using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMovementHandler : MonoBehaviour
{

    [SerializeField] private GameObject selectionObject;
    [SerializeField] private float hopDuration = 0.28f;
    [SerializeField] private float hopHeight = 0.5f;
    [SerializeField] private float hopStretch = 0.15f;
    [SerializeField] private float landSquash = 0.2f;
    [SerializeField] private float landDuration = 0.08f;
    [SerializeField] private GameObject movementCardFolder;

    private GameObject _currentSelectionObject;
    private bool _canMove;

    private GameObject[,] _grid;
    private Vector2Int _playerPosition;

    private List<GameObject> _walkedTiles = new List<GameObject>();
    private GameObject _currentTile;


    private int _walkedTileNumber;
    private TMP_Text _walkedTileNumberText;

    private GameObject _card;

    private Transform _playerObject;

    public void StartMovement(GameObject card, int movement)
    {
        _walkedTiles.Clear();
        _card = card;
        _walkedTileNumber = movement;
        _canMove = true;
        _currentSelectionObject = Instantiate(selectionObject);
        _grid = GridHandler.Instance.ReturnGrid();
        
        if (TryGetComponent(out PlayerData playerData))
        {
            _playerPosition = playerData.ReturnPlayerPosition();
            _playerObject = playerData.ReturnPlayerObject();
        }

        if (_currentSelectionObject.TryGetComponent(out PlacementSelectorHandler placementSelectorHandler))
        {
            _walkedTileNumberText = placementSelectorHandler.ReturnMovementText();
        } 

        SetSelectedObject(_playerPosition);
        _walkedTiles.Add(_currentTile);
        SetNumber();

        HandleCPU();
    }

    private void HandleCPU()
    {
        if (IsCPU())
        {
            if (!TryGetComponent(out CPUMovementHandler cpuMovementHandler))
            {
                cpuMovementHandler = gameObject.AddComponent<CPUMovementHandler>();
            }

            cpuMovementHandler.StartCPUMovement(_playerPosition, _walkedTileNumber);
        }
    }



    public void MoveSelectionObject(InputAction.CallbackContext context)
    {
        if (!context.performed || !_canMove || IsCPU()) return;

        Vector2 direction = context.ReadValue<Vector2>();

        MoveDirection(direction);

    }

    public void MoveDirection(Vector2 direction)
    {

        Vector2Int gridDirection = ReturnGridDirection(direction);
        if (gridDirection == Vector2Int.zero) return;

        Vector2Int newPosition = _playerPosition + gridDirection;

        if (!IsValidPosition(newPosition)) return;
        SetSelectedObject(newPosition);
        CheckIfTileIsPreviousInList();
        SetNumber();
    }

    private Vector2Int ReturnGridDirection(Vector2 direction)
    {
        if (direction == Vector2.zero) return Vector2Int.zero;

        return Mathf.Abs(direction.x) >= Mathf.Abs(direction.y)
            ? new Vector2Int(direction.x > 0 ? 1 : -1, 0)
            : new Vector2Int(0, direction.y > 0 ? 1 : -1);
    }

    private bool IsCPU()
    {
        return TryGetComponent(out PlayerOrCPUChecker playerOrCPUChecker) && playerOrCPUChecker.PlayerOrCPU() == PlayerOrCPU.CPU;
    }

    public void SelectSpaceInput(InputAction.CallbackContext context)
    {
        if (!context.performed || !_canMove || IsCPU() || _walkedTileNumber != 0) return;

        SelectSpace();
    }

    public void SelectSpace()
    {
        _canMove = false;
        DestroyCard();
        DestroySelectionObject();

        StartCoroutine(MovePlayerHandler());
    }

    private void DestroySelectionObject()
    {
        Destroy(_currentSelectionObject);
    }

    private void DestroyCard()
    {
        if (TryGetComponent(out PlayerData playerData))
        {
            if (_card.TryGetComponent(out BasicCardHandler cardHandler))
            {
                playerData.RemoveBasicCard(cardHandler);
            }

            if (_card.TryGetComponent(out MovementCardHandling movementCard))
            {
                playerData.RemoveMovementCard(movementCard);
            }
        }

        Destroy(_card);
    }

    private void SetSelectedObject(Vector2Int position)
    {
        _currentSelectionObject.transform.position = GridHandler.Instance.ReturnPosition(position);
        _playerPosition = position;
        _currentTile = _grid[position.x, position.y];

    }

    private void CheckIfTileIsPreviousInList()
    {
        if (_walkedTiles.Count >= 2 && _currentTile == _walkedTiles[_walkedTiles.Count - 2])
        {
            _walkedTiles.RemoveAt(_walkedTiles.Count - 1);
            _walkedTileNumber++;      
        }

        else
        {
            _walkedTiles.Add(_currentTile);
            _walkedTileNumber--;
        }
    }

    

    private bool IsValidPosition(Vector2Int position)
    {

        if (_walkedTileNumber == 0)
        {
            return IsBackwards(position);
            
            
        }
        return position.x >= 0 && position.x < _grid.GetLength(0) &&
        position.y >= 0 && position.y < _grid.GetLength(1);
    }

    private bool IsBackwards(Vector2Int position)
    {
        if (position.x < 0 || position.x >= _grid.GetLength(0) || position.y < 0 || position.y >= _grid.GetLength(1))
        {
            return false;
        }
        GameObject nextTile = _grid[position.x, position.y];

        if (_walkedTiles.Count >= 2 && nextTile == _walkedTiles[_walkedTiles.Count - 2])
        {
            return true;
            
        }

        return false;
    }

    private void SetNumber()
    {
        _walkedTileNumberText.text = _walkedTileNumber.ToString();
    }

    private IEnumerator MovePlayerHandler()
    {
        _walkedTiles.RemoveAt(0);

        for (int i = 0; i < _walkedTiles.Count; i++)
        {
            Vector3 position = ReturnPosition(_walkedTiles[i]);

            yield return StartCoroutine(MoveToPosition(_walkedTiles[i], position));

            GetWalkedTileCollectible(_walkedTiles[i]);
        }

        if (TryGetComponent(out PlayerData playerData))
        {
            playerData.SetPosition(_playerPosition);
        }

        if (TryGetComponent(out PlayerTurnHandling playerTurnHandling))
        {
            movementCardFolder?.SetActive(false);
            playerTurnHandling.PlayerChooseCard();
        }

    }

    private Vector3 ReturnPosition(GameObject tile)
    {
        return tile.transform.position + Vector3.up * 0.2f;
    }
    private IEnumerator MoveToPosition(GameObject tile, Vector3 position)
    {
        yield return BoardHop.Hop(_playerObject, position, hopDuration, hopHeight, hopStretch);
        yield return BoardHop.Squash(_playerObject, landDuration, landSquash);
    }

    private void GetWalkedTileCollectible(GameObject tile)
    {
        if (tile.TryGetComponent(out GridTile gridTile))
        {
            gridTile.OnWalk(transform);
        }
    }
    

    
    

    

    
}
