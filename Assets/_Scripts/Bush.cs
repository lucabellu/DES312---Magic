using UnityEngine;

public class Bush : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
}
