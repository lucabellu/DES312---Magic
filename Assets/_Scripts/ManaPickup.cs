using System.Collections;
using UnityEngine;

public class ManaPickup : MonoBehaviour
{
    [SerializeField] private float moveDistance;
    [SerializeField] private float animationDuration;

    private Transform player;
    private bool isAnimating = false;

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.TryGetComponent<PlayerMovement>(out PlayerMovement player) && !isAnimating && !CastSpell.Instance.ManaMaxed()) {
            this.player = player.transform;
            StartCoroutine(AnimateTowardsPlayer());
        }
    }

    private IEnumerator AnimateTowardsPlayer() {
        isAnimating = true;

        Vector3 startPos = transform.position;
        Vector3 direction = (transform.position - player.position).normalized;
        Vector3 awayPos = startPos + direction * moveDistance;

        float elapsed = 0f;
        while (elapsed < animationDuration) {
            transform.position = Vector3.Lerp(startPos, awayPos, elapsed / animationDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < animationDuration) {
            float t = elapsed / animationDuration;
            float easedT = Mathf.Pow(t, 3);
            transform.position = Vector3.Lerp(awayPos, player.position, easedT);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = player.position;

        CastSpell.Instance.ChangeMana(true);

        Destroy(gameObject);

        isAnimating = false;
    }
}
