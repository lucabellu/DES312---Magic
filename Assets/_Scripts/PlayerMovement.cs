using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance { get; private set; }

    private Rigidbody2D rb;
    private Vector2 movement;

    [SerializeField] private float moveSpeed;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();

        if (Instance == null) {
            Instance = this;
        }
    }

    private void Update() {
        movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    private void FixedUpdate() {
        rb.linearVelocity = movement.normalized * Time.fixedDeltaTime * moveSpeed;
    }
}
