using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Slider healthBar;

    private void OnEnable() {
        PlayerMovement.Instance.OnHealthChanged += PlayerHealthUI_OnHealthChanged;
    }

    private void OnDisable() {
        PlayerMovement.Instance.OnHealthChanged -= PlayerHealthUI_OnHealthChanged;
    }

    private void PlayerHealthUI_OnHealthChanged(float value) {
        healthBar.value = value;
    }
}
