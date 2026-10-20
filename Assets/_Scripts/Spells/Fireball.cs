using Unity.VisualScripting;
using UnityEngine;

public class Fireball : SpellBase
{
    private Rigidbody2D rb;
    public Transform target;
    public float speed;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    protected override void Start() {
        base.Start();


        
        rb.linearVelocity = (target.position - transform.position).normalized * speed * power;
    }
}
