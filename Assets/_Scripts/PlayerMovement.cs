using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour, IDamageable
{
    public static PlayerMovement Instance { get; private set; }

    private Rigidbody2D rb;
    private Animator animator;
    public Vector2 movement { get; private set; }

    [SerializeField] private float baseMoveSpeed;
    [SerializeField] private float buffedMoveSpeed;
    private float currentMoveSpeed;

    [SerializeField] private float maxHealth;
    private float currentHealth;

    private bool hasIframes = false;
    private float iframeTimer;
    [SerializeField] private float iframeDuration;

    public Action<float> OnHealthChanged;

    private SpriteRenderer playerSprite;

    public Action OnPlayerDeath;

    [SerializeField] private GameObject speedTrail;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        playerSprite = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();

        if (Instance == null) {
            Instance = this;
        }

        currentHealth = maxHealth;
        iframeTimer = iframeDuration;

        currentMoveSpeed = baseMoveSpeed;
    }

    private void Start() {
        OnHealthChanged?.Invoke(GetHealthPercentage());
    }

    private void Update() {
        movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        animator.SetBool("IsMoving", movement.sqrMagnitude > 0);

        if (Mathf.Abs(movement.x) > 0.01f) {
            playerSprite.flipX = movement.x < 0f;
        }

        if (hasIframes) {
            iframeTimer -= Time.deltaTime;

            if (iframeTimer <= 0) {
                hasIframes = false;
                iframeTimer = iframeDuration;
            }
        }
    }

    private void FixedUpdate() {
        rb.linearVelocity = movement.normalized * Time.fixedDeltaTime * currentMoveSpeed;
    }

    public void OnDamaged(float damage) {

        if (hasIframes) return;

        currentHealth -= damage;
        hasIframes = true;
        OnHealthChanged?.Invoke(GetHealthPercentage());
        StartCoroutine(HitFlash());

        if (currentHealth <= 0) {
            OnPlayerDeath?.Invoke();
        }
    }

    public void Heal(float health) {
        currentHealth = Mathf.Min(currentHealth += health, maxHealth);
        OnHealthChanged?.Invoke(GetHealthPercentage());
    }

    public void SetMoveSpeed(bool increase) {
        currentMoveSpeed = increase ? buffedMoveSpeed : baseMoveSpeed;
        speedTrail.SetActive(increase);
    }

    private float GetHealthPercentage() {
        return currentHealth / maxHealth;
    }

    private IEnumerator HitFlash() {
        playerSprite.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        playerSprite.color = Color.white;
    }
}
