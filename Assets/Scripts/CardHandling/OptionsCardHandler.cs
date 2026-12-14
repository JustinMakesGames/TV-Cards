using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class OptionsCardHandler : BasicCardHandler, ICardHandler
{

    [SerializeField] private Transform cardFolder;
    [SerializeField] private string noCardsMessage = "You have no cards of this type. Please select something else.";

    public Transform ReturnCardFolder()
    {
        return cardFolder;
    }

    public override void OnPressed(Transform player)
    {
        base.OnPressed(player);

        if (cardFolder == null || cardFolder.childCount == 0)
        {
            StartCoroutine(ShowNoCardsMessage(player));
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

    private IEnumerator ShowNoCardsMessage(Transform player)
    {
        bool isCPU = player.TryGetComponent(out PlayerOrCPUChecker checker) && checker.PlayerOrCPU() == PlayerOrCPU.CPU;

        if (!isCPU && DialogueSystem.Instance && Enum.TryParse(player.name, out Players playerKind))
        {
            yield return DialogueSystem.Instance.HandleSingularDialogue(noCardsMessage, playerKind);
        }

        if (player.TryGetComponent(out PlayerTurnHandling turnHandling))
        {
            turnHandling.PlayerChooseCard(gameObject);
        }
    }

    
}
