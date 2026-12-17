using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class DialogueSystem : MonoBehaviour
{
    public static DialogueSystem Instance;

    [SerializeField] private GameObject dialogueGameObject;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject optionsTab;
    [SerializeField] private GameObject pictureFrame;
    [SerializeField] private Image pictureImage;

    private DialogueBox _currentDialogueBox;
    private bool _canContinueDialogue;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public IEnumerator HandleSingularDialogue(string dialogue)
    {
        yield return HandleSingularDialogue(dialogue, CharacterSelectionApplier.HostCharacter);
    }

    public IEnumerator HandleSingularDialogue(string dialogue, Players player)
    {
        ShowPicture(null);
        dialogueGameObject?.SetActive(true);
        yield return StartCoroutine(HandleDialogueLine(dialogue, player));
        dialogueGameObject?.SetActive(false);
    }

    private IEnumerator HandleDialogueLine(string dialogue)
    {
        yield return HandleDialogueLine(dialogue, CharacterSelectionApplier.HostCharacter);
    }

    private IEnumerator HandleDialogueLine(string dialogue, Players player)
    {
        _canContinueDialogue = false;
        yield return StartCoroutine(ShowDialogue(dialogue));
        PlayerHolder.SetPlayerDialogueOption(player);

        while (!_canContinueDialogue)
        {
            yield return null;
        }
    }

    public IEnumerator HandleDialogue(string dialogueType)
    {

        _currentDialogueBox = DialogueHolder.Instance.ReturnDialogueBox(dialogueType);
        if (_currentDialogueBox == null) yield break;

        dialogueGameObject?.SetActive(true);
        for (int i = 0; i < _currentDialogueBox.dialogueLines.Length; i++)
        {
            ShowPicture(ReturnLinePicture(_currentDialogueBox, i));
            yield return StartCoroutine(HandleDialogueLine(_currentDialogueBox.dialogueLines[i]));
        }
        ShowPicture(null);

        if (_currentDialogueBox.hasChoice)
        {
            HandleChoice();
        }

        else
        {
            dialogueGameObject?.SetActive(false);
        }

    }


    public IEnumerator HandleDialogue(string dialogueType, Players player)
    {

        _currentDialogueBox = DialogueHolder.Instance.ReturnDialogueBox(dialogueType);
        if (_currentDialogueBox == null) yield break;

        dialogueGameObject?.SetActive(true);
        for (int i = 0; i < _currentDialogueBox.dialogueLines.Length; i++)
        {
            ShowPicture(ReturnLinePicture(_currentDialogueBox, i));
            _canContinueDialogue = false;
            yield return StartCoroutine(ShowDialogue(_currentDialogueBox.dialogueLines[i]));
            PlayerHolder.SetPlayerDialogueOption(player);

            while (!_canContinueDialogue)
            {
                yield return null;
            }

        }
        ShowPicture(null);

        if (_currentDialogueBox.hasChoice)
        {
            HandleChoice();
        }

        else
        {
            dialogueGameObject?.SetActive(false);
        }

    }
    private void HandleChoice()
    {
        optionsTab.SetActive(true);

        GameObject[,] possibleSelectedGameObjects = new GameObject[1, optionsTab.transform.childCount];

        for (int i = 0; i < optionsTab.transform.childCount; i++)
        {
            possibleSelectedGameObjects[0, i] = optionsTab.transform.GetChild(i).gameObject;
        }

        PlayerHolder.SetPlayerUISelection(CharacterSelectionApplier.HostCharacter, possibleSelectedGameObjects);
    }

    public void PlayerChoosesFirstOption()
    {
        dialogueGameObject?.SetActive(false);
        _currentDialogueBox.firstOption?.Invoke(true);
        optionsTab?.SetActive(false);
    }

    public void PlayersChoosesSecondOption()
    {
        dialogueGameObject?.SetActive(false);
        _currentDialogueBox.secondOption?.Invoke(true);
        optionsTab?.SetActive(false);
    }
    private Sprite ReturnLinePicture(DialogueBox dialogueBox, int line)
    {
        if (dialogueBox.linePictures == null || line >= dialogueBox.linePictures.Length) return null;
        return dialogueBox.linePictures[line];
    }

    private void ShowPicture(Sprite picture)
    {
        if (pictureImage) pictureImage.sprite = picture;
        if (pictureFrame) pictureFrame.SetActive(picture != null);
    }

    public void ContinueDialogue()
    {
        _canContinueDialogue = true;
    }

    public IEnumerator ShowDialogue(string text)
    {
        string currentText = "";

        for (int i = 0; i < text.Length; i++)
        {
            currentText += text[i];
            dialogueText.text = currentText;
            yield return new WaitForSeconds(.02f);
        }
    }

}
