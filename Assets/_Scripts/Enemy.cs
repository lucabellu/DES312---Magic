using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    private float moveSpeed;
    private float damage;
    private float health;
    private float attackDelay;

    private bool canMove;
    private Rigidbody2D rb;

    private bool isFrozen = false;

    private float scrollDropChance;
    [SerializeField] private GameObject scrollPrefab;
    [SerializeField] private GameObject manaPickupPrefab;
    [SerializeField] private float bigEnemyHealthMulti = 1f;

    [SerializeField] private float stopDistance;

    private float attackTimer;

    private SpriteRenderer spriteRenderer;

    [SerializeField] private bool isMenuEnemy = false;

    [SerializeField] private GameObject damageTextPrefab;
    [SerializeField] private Vector3 damageTextOffset;

    private float teleportTimer;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        canMove = true;
    }

    private void Start() {
        spriteRenderer.color = Color.white;

        if (isMenuEnemy) health = bigEnemyHealthMulti;
    }


    public void InitialiseStats(float moveSpeed, float damage, float attackDelay, float health, float scrollDropChance) {
        this.moveSpeed = moveSpeed;
        this.damage = damage;
        this.attackDelay = attackDelay;
        this.health = bigEnemyHealthMulti * health;
        this.scrollDropChance = scrollDropChance;
    }

    private void Update() {

        Vector2 playerPosition = PlayerMovement.Instance.transform.position;

        if (Vector2.Distance(transform.position, playerPosition) >= stopDistance && !isFrozen) {
            canMove = true;
            
        } else {
            canMove = false;
            if (!isFrozen && !isMenuEnemy) Attack();
        }

        teleportTimer -= Time.deltaTime;

        if (teleportTimer < 0) {

            teleportTimer = 5f;

            if (IsOutOfRange()) {
                transform.position = TeleportPosition();
            }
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
        GameObject damageText = Instantiate(damageTextPrefab, transform.position + damageTextOffset, Quaternion.identity);
        damageText.GetComponent<DamageNumber>().SetText(damage);
        StartCoroutine(HitFlash());
    }

    public void SetSprite(Sprite sprite) {
        spriteRenderer.sprite = sprite;
    }

    private IEnumerator HitFlash() {

        if (spriteRenderer.color != Color.red) {
            Color previousColour = spriteRenderer.color; //works with freeze colour change
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.05f);
            spriteRenderer.color = previousColour;
        }

        if (health <= 0) {
            EnemySpawner.Instance.enemies.Remove(transform);
            TrySpawnScroll();
            EnemyCounter.Instance.IncreaseCounter();
            CastSpell.Instance.enemiesDefeated++;

            Instantiate(manaPickupPrefab, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
    }

    public void FreezeEnemy(float duration, bool manaFreeze) {
        canMove = false;
        isFrozen = true;
        spriteRenderer.color = manaFreeze ? Color.purple : Color.blue;
        StartCoroutine(UnfreezeEnemy(duration));
    }

    private IEnumerator UnfreezeEnemy(float duration) {

        yield return new WaitForSeconds(duration);
        canMove = true;
        isFrozen = false;
        spriteRenderer.color = Color.white;

    }

    public void ApplyKnockback(Vector3 source, float force) {
        Vector2 direction = (transform.position - source).normalized;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
    }

    private void TrySpawnScroll() {
        if (UnityEngine.Random.value <= scrollDropChance) {
            Instantiate(scrollPrefab, transform.position, Quaternion.identity);
        }
    }

    private bool IsOutOfRange() {
        return Vector2.Distance(transform.position, PlayerMovement.Instance.transform.position) > 50f;
    }

    private Vector3 TeleportPosition() {

        Vector3 playerPos = PlayerMovement.Instance.transform.position;
        Vector2 playerMovement = PlayerMovement.Instance.movement;

        if (playerMovement.magnitude < 0.1f) return (Vector2)playerPos + Vector2.right * 50f; // prevent enemies spawning on player when standing still

        return (Vector2)playerPos + playerMovement.normalized * 50f;
    }

}
