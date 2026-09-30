using UnityEngine;
using UnityEngine.PlayerLoop;

public class Enemy : MonoBehaviour, IDamageable
{
    private float moveSpeed;
    private float damage;
    private float health;
    private float attackDelay;

    private bool canMove;
    private Rigidbody2D rb;

    [SerializeField] private float stopDistance;

    private float attackTimer;

    private SpriteRenderer spriteRenderer;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        canMove = true;
    }


    public void InitialiseStats(float moveSpeed, float damage, float attackDelay, float health) {
        this.moveSpeed = moveSpeed;
        this.damage = damage;
        this.attackDelay = attackDelay;
        this.health = health;
    }

    private void Update() {

        Vector2 playerPosition = PlayerMovement.Instance.transform.position;

        if (Vector2.Distance(transform.position, playerPosition) >= stopDistance) {
            //canMove = true;
            
        } else {
            //canMove = false;
            Attack();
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

        Vector2 movement = playerPosition - targetPosition;

        spriteRenderer.flipX = movement.x < 0f;
    }

    private void Attack() {
        attackTimer -= Time.deltaTime;

        if (attackTimer < 0) {
            PlayerMovement.Instance.OnDamaged(damage);
            attackTimer = attackDelay;
        }
    }

    public void OnDamaged(float damage) {
        health -= damage;

        if (health <= 0) {
            EnemySpawner.Instance.Enemies.Remove(transform);
            Destroy(gameObject);
        }
    }

    public void SetSprite(Sprite sprite) {
        spriteRenderer.sprite = sprite;
    }
}
