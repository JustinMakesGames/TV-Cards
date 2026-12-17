using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class OptionsCardHandler : BasicCardHandler, ICardHandler
{

    [SerializeField] private Transform cardFolder;

    public Transform ReturnCardFolder()
    {
        return cardFolder;
    }

    public override void OnPressed(Transform player)
    {
        base.OnPressed(player);

        if (cardFolder == null || cardFolder.childCount == 0)
        {
            ShowNoCards(player);
            return;
        }

        cardFolder.gameObject?.SetActive(true);
        List<GameObject> cards = ListOfChildren.ReturnListOfChildren(cardFolder);

        if (player.TryGetComponent(out PlayerTurnHandling playerTurnHandling))
        {
            playerTurnHandling.OpenCardFolder(cardFolder);
        }

        if (player.TryGetComponent(out PlayerCardPickSystem cardPickSystem))
        {
            cardPickSystem.SetCards(cards);
        }


        gameObject.SetActive(false);
        transform.parent.gameObject?.SetActive(false);
        
    }

    private void ShowNoCards(Transform player)
    {
        if (!player.TryGetComponent(out PlayerTurnHandling turnHandling)) return;

        bool isCPU = player.TryGetComponent(out PlayerOrCPUChecker checker) && checker.PlayerOrCPU() == PlayerOrCPU.CPU;

        if (isCPU || cardFolder == null)
        {
            turnHandling.PlayerChooseCard(gameObject);
            return;
        }

        turnHandling.ShowNoCards(cardFolder);
    }

    
}
