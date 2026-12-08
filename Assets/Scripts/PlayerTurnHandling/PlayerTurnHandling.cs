using System.Collections.Generic;
using UnityEngine;

public class PlayerTurnHandling : MonoBehaviour
{
    [SerializeField] private Transform optionsFolder;

    private Transform _openCardFolder;

    public void StartPlayerTurn()
    {
        foreach (GameObject option in ListOfChildren.ReturnListOfChildren(optionsFolder))
        {
            option.SetActive(true);
        }

        PlayerChooseCard();
    }

    public void PlayerChooseCard()
    {
        PlayerChooseCard(null);
    }

    private void PlayerChooseCard(GameObject startOption)
    {
        if (TryGetComponent(out PlayerCardPickSystem cardPickSystem))
        {
            optionsFolder.gameObject.SetActive(true);
            cardPickSystem.SetCards(ReturnAvailableOptions(), startOption);
        }
    }

    public void OpenCardFolder(Transform cardFolder)
    {
        _openCardFolder = cardFolder;
    }

    public bool CanGoBack()
    {
        return _openCardFolder != null && _openCardFolder.gameObject.activeInHierarchy;
    }

    public void GoBackToOptions()
    {
        if (!CanGoBack()) return;

        GameObject cardFolder = _openCardFolder.gameObject;
        _openCardFolder = null;

        cardFolder.SetActive(false);
        GameObject option = RestoreOption(cardFolder);
        PlayerChooseCard(option);
    }

    public GameObject RestoreOption(GameObject cardFolder)
    {
        GameObject restoredOption = null;

        foreach (GameObject option in ListOfChildren.ReturnListOfChildren(optionsFolder))
        {
            if (option.TryGetComponent(out OptionsCardHandler optionsCard) && optionsCard.ReturnCardFolder() == cardFolder.transform)
            {
                option.SetActive(true);
                restoredOption = option;
            }
        }

        return restoredOption;
    }

    private List<GameObject> ReturnAvailableOptions()
    {
        List<GameObject> available = new List<GameObject>();

        foreach (GameObject option in ListOfChildren.ReturnListOfChildren(optionsFolder))
        {
            if (!option.activeSelf) continue;

            // Don't offer a card folder (e.g. Event) when the player has no cards in it.
            if (option.TryGetComponent(out OptionsCardHandler optionsCard)
                && optionsCard.ReturnCardFolder() != null
                && optionsCard.ReturnCardFolder().childCount == 0) continue;

            available.Add(option);
        }

        return available;
    }
}
