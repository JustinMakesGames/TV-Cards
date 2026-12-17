using System.Collections.Generic;
using UnityEngine;

public class PlayerTurnHandling : MonoBehaviour
{
    [SerializeField] private Transform optionsFolder;
    [SerializeField] private GameObject noCardsFolder;
    [SerializeField] private GameObject noCardsCard;

    private Transform _openCardFolder;

    public void StartPlayerTurn()
    {
        if (noCardsFolder) noCardsFolder.SetActive(false);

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

    public void PlayerChooseCard(GameObject startOption)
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

    public void ShowNoCards(Transform cardFolder)
    {
        if (!noCardsFolder || !noCardsCard || !TryGetComponent(out PlayerCardPickSystem cardPickSystem))
        {
            PlayerChooseCard(null);
            return;
        }

        cardFolder.gameObject.SetActive(true);
        _openCardFolder = cardFolder;

        optionsFolder.gameObject.SetActive(false);
        noCardsFolder.SetActive(true);
        cardPickSystem.SetCards(new List<GameObject> { noCardsCard });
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

        if (noCardsFolder) noCardsFolder.SetActive(false);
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
            if (option.activeSelf) available.Add(option);
        }

        return available;
    }
}
