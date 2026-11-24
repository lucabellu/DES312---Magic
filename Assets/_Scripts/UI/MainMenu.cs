using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainContainer;
    [SerializeField] private GameObject tutorialContainer;

    private bool isInTutorial = false;

    public void PlayGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ToggleTutorial() {
        mainContainer.SetActive(isInTutorial);
        tutorialContainer.SetActive(!isInTutorial);
        isInTutorial = !isInTutorial;
    }

    public void Quit() {
        Application.Quit();
    }
}
