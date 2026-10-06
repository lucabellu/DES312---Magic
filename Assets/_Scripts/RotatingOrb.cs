using UnityEngine;

public class RotatingOrb : MonoBehaviour
{
    [SerializeField] private float radius;
    private float angle = 0f;
    [SerializeField] private float baseLifetime;

    [SerializeField] private float baseDamage;
    [SerializeField] private float baseSpeed;
    public float power;
    private float poweredDamage;
    private float poweredSpeed;
    private float poweredLifetime;

    private void Start() {

        poweredDamage = baseDamage + power * 5;
        poweredSpeed = baseSpeed + power * 5;
        poweredLifetime = baseLifetime + power * 5;

        Destroy(gameObject, poweredLifetime);
    }

    // Update is called once per frame
    void Update()
    {
        Transform target = PlayerMovement.Instance.transform;

        float x = target.position.x + Mathf.Cos(angle) * radius;
        float y = target.position.y + Mathf.Sin(angle) * radius;
        float z = target.position.z;

        transform.position = new Vector3(x, y, z);

        angle += poweredSpeed * Time.deltaTime;

    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.TryGetComponent<Enemy>(out Enemy enemy)) {
            enemy.OnDamaged(poweredDamage);
        }
    }
}
