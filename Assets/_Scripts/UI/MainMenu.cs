using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainContainer;
    [SerializeField] private GameObject optionsContainer;

    private bool isInOptions = false;

    public void PlayGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ToggleOptions() {
        mainContainer.SetActive(isInOptions);
        optionsContainer.SetActive(!isInOptions);
        isInOptions = !isInOptions;
    }

    public void Quit() {
        Application.Quit();
    }
}
