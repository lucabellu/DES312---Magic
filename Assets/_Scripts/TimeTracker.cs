using UnityEngine;

public class TimeTracker : MonoBehaviour
{
    public static TimeTracker Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public float timeElapsed;
    private void Start()
    {
        timeElapsed = 0f;
    }

    private void Update() {
        timeElapsed += Time.deltaTime;
    }

    public void ResetTimer() {
        timeElapsed = 0;
    }


}
