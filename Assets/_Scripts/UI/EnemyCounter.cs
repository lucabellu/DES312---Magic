using TMPro;
using UnityEngine;

public class EnemyCounter : MonoBehaviour
{
    public static EnemyCounter Instance;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        }
    }

    [SerializeField] private TextMeshProUGUI counterText;

    private int enemyCounter = 0;

    private void Start() {
        counterText.text = enemyCounter.ToString();
    }

    public void IncreaseCounter() {
        enemyCounter++;
        counterText.text = enemyCounter.ToString();
    }
}
