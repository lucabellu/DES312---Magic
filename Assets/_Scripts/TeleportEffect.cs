using UnityEngine;

public class TeleportEffect : MonoBehaviour
{
    private void OnEnable() {
        transform.localScale = new Vector3(1,1,1);
    }

    private void Update() {
        transform.localScale += new Vector3(0.2f, 0.2f, 0);
    }

    private void OnDisable() {
        transform.localScale = new Vector3(1, 1, 1);
    }
}
