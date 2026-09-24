using UnityEngine;
using UnityEngine.PlayerLoop;

public class Enemy : MonoBehaviour
{
    private float moveSpeed;
    private bool canMove;
    private Rigidbody2D rb;

    [SerializeField] private float stopDistance;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();

        canMove = true;
    }


    public void SetMoveSpeed(float speed) {
        moveSpeed = speed;
    }

    private void Update() {

        Vector2 playerPosition = PlayerMovement.Instance.transform.position;

        if (Vector2.Distance(transform.position, playerPosition) >= stopDistance) {
            canMove = true;
            
        } else {
            canMove = false;
        }

    }

    private void FixedUpdate() {
        if (canMove) {
            MoveEnemy();
        }
    }

    private void MoveEnemy() {

        Vector2 playerPosition = PlayerMovement.Instance.transform.position;

        Vector2 targetPosition = Vector2.MoveTowards(rb.position, playerPosition, moveSpeed * Time.fixedDeltaTime);

        rb.MovePosition(targetPosition);
    }
}
