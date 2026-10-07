using UnityEngine;

public class Fireball : SpellBase
{
    private Rigidbody2D rb;
    public Transform target;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    protected override void Start() {
        base.Start();
        rb.linearVelocity = (target.position - transform.position).normalized * poweredSpeed;
    }
}
