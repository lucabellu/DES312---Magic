using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    private TextMeshProUGUI timerText;

    private void Awake() {
        timerText = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        timerText.text = "00 : 00";
    }

    // Update is called once per frame
    void Update()
    {
        timerText.text = Mathf.Floor(TimeTracker.Instance.timeElapsed / 60).ToString("00") + " : " + Mathf.FloorToInt(TimeTracker.Instance.timeElapsed % 60).ToString("00");
    }
}
