using UnityEngine;

public class RotatingOrb : SpellBase
{
    [SerializeField] private float radius;
    private float angle = 0f;
    public bool reverseDirection = false;

    protected override void Start() {
        base.Start();
        if (reverseDirection) poweredSpeed *= -1;
        transform.position = PlayerMovement.Instance.transform.position;
    }

    // Update is called once per frame
    private void Update()
    {
        Rotate(poweredSpeed);
    }

    private void Rotate(float speed) {
        Transform target = PlayerMovement.Instance.transform;

        float x = target.position.x + Mathf.Cos(angle) * radius;
        float y = target.position.y + Mathf.Sin(angle) * radius;
        float z = target.position.z;

        transform.position = new Vector3(x, y, z);

        angle += poweredSpeed * Time.deltaTime;
    }
}
