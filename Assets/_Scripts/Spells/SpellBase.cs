using UnityEngine;

public abstract class SpellBase : MonoBehaviour
{
    [SerializeField] private float baseDamage;
    [SerializeField] private float baseSpeed;
    [SerializeField] private float baseLifetime;

    public bool destroyOnHit = true;
    public bool knockbackEnemy = false;

    [SerializeField] private float powerMultiplier = 5f;

    public float power;
    public bool isManaPowered = false;

    [SerializeField] private SpellType spellType;

    protected float poweredDamage;
    protected float poweredSpeed;
    protected float poweredLifetime;

    protected virtual void Start() {

        poweredDamage = baseDamage + power * powerMultiplier;
        poweredSpeed = baseSpeed + power * powerMultiplier;
        poweredLifetime = baseLifetime + power * powerMultiplier;

        Destroy(gameObject, poweredLifetime);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision) {

        float damage;

        if (collision.TryGetComponent<Enemy>(out Enemy enemy)) {
            enemy.OnDamaged(damage = isManaPowered ? poweredDamage * 2f : poweredDamage);
            CastSpell.Instance.UpdateStat(spellType, poweredDamage);
            if (knockbackEnemy) {
                enemy.ApplyKnockback(CastSpell.Instance.transform.position, 5f);
                enemy.FreezeEnemy(0.5f, false);
            }
            if (destroyOnHit) Destroy(gameObject);
        }
    }
}
