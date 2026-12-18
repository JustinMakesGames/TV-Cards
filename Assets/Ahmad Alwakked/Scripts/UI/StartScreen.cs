// Het startscherm met de titel, vijf willekeurige figuren en de PLAY-knop.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartScreen : MonoBehaviour
{
    [SerializeField] Image[] showcase;   // 5 plaatjes die op en neer wippen
    [SerializeField] Button playButton;

    public event Action PlayClicked;

    void Awake() { ClickFallback.Listen(playButton, () => PlayClicked?.Invoke()); }

    // Toont de figuren. Het scherm zelf wordt aangezet door ScreenFlow.
    public void Show(IList<CharacterData> randomCharacters)
    {
        for (int i = 0; i < showcase.Length; i++)
        {
            bool has = i < randomCharacters.Count;
            showcase[i].gameObject.SetActive(has);
            if (has) showcase[i].sprite = randomCharacters[i].idle[0];
        }
    }
}
