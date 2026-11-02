using UnityEngine;
using UnityEngine.UI;

public class ManaUI : MonoBehaviour
{
    [SerializeField] private Image manaBar;

    private void Start() {
        manaBar.fillAmount = 0;
    }

    private void OnEnable() {
        CastSpell.Instance.OnManaChanged += CastSpell_OnManaChanged;
    }

    private void OnDisable() {
        CastSpell.Instance.OnManaChanged -= CastSpell_OnManaChanged;
    }

    private void CastSpell_OnManaChanged(float value) {
        manaBar.fillAmount = value;
    }
}
