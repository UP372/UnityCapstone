
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CharacterSelection : MonoBehaviour
{
    [System.Serializable]
    public class Character
    {
        public string characterName;
        public string description;
        public Sprite characterImage;
        public string startingScene;
    }

    public Character[] characters;

    public Image characterImage;
    public TMP_Text characterName;
    public TMP_Text characterDescription;

    private int currentCharacter = 0;

    void Start()
    {
        if (characters.Length > 0)
        {
            ShowCharacter();
        }
    }

    public void NextCharacter()
    {
        currentCharacter++;

        if (currentCharacter >= characters.Length)
        {
            currentCharacter = 0;
        }

        ShowCharacter();
    }

    public void PreviousCharacter()
    {
        currentCharacter--;

        if (currentCharacter < 0)
        {
            currentCharacter = characters.Length - 1;
        }

        ShowCharacter();
    }

    void ShowCharacter()
    {
        Character selected = characters[currentCharacter];

        characterName.text = selected.characterName;
        characterDescription.text = selected.description;
        characterImage.sprite = selected.characterImage;
    }

    public void ContinueGame()
    {
        string scene = characters[currentCharacter].startingScene;

        SceneManager.LoadScene(scene);
    }
}
