using UnityEngine;

public class RotatingOrb : SpellBase
{
    [SerializeField] private float radius;
    private float angle = 0f;
    public bool reverseDirection = false;

    // Update is called once per frame
    private void Update()
    {
        Rotate(poweredSpeed, reverseDirection);
    }

    private void Rotate(float speed, bool reverse) {
        Transform target = PlayerMovement.Instance.transform;

        float x = target.position.x + Mathf.Cos(angle) * radius;
        float y = target.position.y + Mathf.Sin(angle) * radius;
        float z = target.position.z;

        transform.position = new Vector3(x, y, z);

        if (reverse) poweredSpeed *= -1;

        angle += poweredSpeed * Time.deltaTime;
    }
}
