using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    private TextMeshProUGUI timerText;
    private float elapsedTime;

    private void Awake() {
        timerText = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        timerText.text = "00 : 00";
        elapsedTime = 0;
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        timerText.text = Mathf.Floor(elapsedTime / 60).ToString("00") + " : " + Mathf.FloorToInt(elapsedTime % 60).ToString("00");
    }
}
