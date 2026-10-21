using UnityEngine;

public class FollowOrb : SpellBase
{
    [SerializeField] private float lagTime;
    public float maxSpeed;
    private Vector3 velocity = Vector3.zero;
    public float lifeTime;

    public Camera camera;

    protected override void Start() {
        base.Start();
        transform.position = CastSpell.Instance.transform.position;
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        Vector3 worldPoint = camera.ScreenToWorldPoint(Input.mousePosition);
        Vector3 offsetPosition = new Vector3(worldPoint.x, worldPoint.y, 0);
        transform.position = Vector3.SmoothDamp(transform.position, offsetPosition, ref velocity, lagTime, maxSpeed);
    }

    private void OnDestroy() {
        PlayerMovement.Instance.SetMoveSpeed(false);
        CastSpell.Instance.canSpawnFollowOrb = true;
    }
}
