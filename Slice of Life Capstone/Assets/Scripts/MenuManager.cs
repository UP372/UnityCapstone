using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void OpenCharacterSelection()
    {
        SceneManager.LoadScene("CharacterSelection");
    }
}
