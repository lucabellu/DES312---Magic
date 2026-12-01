using UnityEngine;

public class SortingOrderSetter : MonoBehaviour
{
    [SerializeField] private bool staticObject;
    [SerializeField] private bool isPlayer;
    private Vector2 movement;
    private SpriteRenderer spriteRenderer;

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (staticObject && TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer)){
            spriteRenderer.sortingOrder = -(int)transform.position.y;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!staticObject) {
            spriteRenderer.sortingOrder = -(int)transform.position.y;
        }
    }
}
