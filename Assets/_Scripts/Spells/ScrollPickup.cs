using System;
using System.Collections.Generic;
using UnityEngine;

public class ScrollPickup : MonoBehaviour
{
    private SpellType spellType;

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.TryGetComponent<CastSpell>(out CastSpell castSpell)) {
            if (castSpell.activeScrolls.Count >= castSpell.maxScrollCount) return;
            castSpell.ChangeScroll(spellType, ScrollUI.Add);
            Destroy(gameObject);
        }
    }

    private void Start() {

        spellType = UnityEngine.Random.value < 0.5f ? SpellType.Heal : SpellType.Freeze;


        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        switch (spellType) {
            case SpellType.Heal:
                spriteRenderer.sprite = CastSpell.Instance.scrollSprites[0];
                break;
            case SpellType.Freeze:
                spriteRenderer.sprite = CastSpell.Instance.scrollSprites[1];
                break;
        }

    }
}
