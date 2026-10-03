using UnityEngine;

public class Fireball : MonoBehaviour
{
    [SerializeField] private float baseDamage;
    [SerializeField] private float baseSpeed;
    public Transform target;
    public float power;
    private float poweredDamage;
    private float poweredSpeed;

    private Rigidbody2D rb;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start() {
        poweredDamage = baseDamage + power * 5;
        poweredSpeed = baseSpeed + power * 5;

        rb.linearVelocity = (target.position - transform.position).normalized * poweredSpeed;
        Destroy(gameObject, 10f);

        print($"Powered speed: {poweredSpeed}, linearVelocity: {rb.linearVelocity}");
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.TryGetComponent<Enemy>(out Enemy enemy)) {
            enemy.OnDamaged(poweredDamage);
            Destroy(gameObject);
        }
    }
}
