using UnityEngine;

public class ResetTimer : MonoBehaviour
{
    private void Start()
    {
        TimeTracker.Instance.ResetTimer();
    }
}
