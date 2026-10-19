using System;
using UnityEngine;
using UnityEngine.UI;

public class SpellUpgradeBars : MonoBehaviour
{
    [SerializeField] private Slider fireballSlider;
    [SerializeField] private Slider followSlider;
    [SerializeField] private Slider orbitSlider;
    [SerializeField] private Slider teleportSlider;

    private void OnEnable() {
        CastSpell.Instance.OnSpellUsed += OnSpellUsed;
    }

    private void OnDisable() {
        CastSpell.Instance.OnSpellUsed -= OnSpellUsed;
    }

    private void Awake() {
        fireballSlider.value = 0;
        followSlider.value = 0;
        orbitSlider.value = 0;
        teleportSlider.value = 0;
    }

    private void OnSpellUsed(float progress, SpellType spellType) {
        switch (spellType) {
            case SpellType.Fireball:
                fireballSlider.value = progress;
                break;

                case SpellType.Follow: 
                followSlider.value = progress; 
                break;

                case SpellType.Orbit:
                teleportSlider.value = progress;
                break;

                case SpellType.Teleport:
                teleportSlider.value = progress;
                break;
        }
    }
}
