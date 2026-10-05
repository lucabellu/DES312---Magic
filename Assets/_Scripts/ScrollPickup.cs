using System;
using UnityEngine;

public class ScrollPickup : MonoBehaviour
{
    [SerializeField] private SpellType spellType;
    public Action<SpellType> OnScrollPickup;

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.TryGetComponent<CastSpell>(out CastSpell castSpell)) {
            castSpell.activeScrolls.Add(spellType);
            OnScrollPickup?.Invoke(spellType); // communicate with UI

            Destroy(gameObject);
        }
    }
}
