using System;
using UnityEngine;

public class ScrollPickup : MonoBehaviour
{
    [SerializeField] private SpellType spellType;

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.TryGetComponent<CastSpell>(out CastSpell castSpell)) {
            if (castSpell.activeScrolls.Count >= castSpell.maxScrollCount) return;
            castSpell.ChangeScroll(spellType, ScrollUI.Add);
            Destroy(gameObject);
        }
    }
}
