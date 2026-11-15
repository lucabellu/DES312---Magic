using UnityEngine;
using UnityEngine.UI;

public class ManaUI : MonoBehaviour
{
    [SerializeField] private Image manaBar;
    [SerializeField] private float duration;

    [SerializeField] private Color colour1;
    [SerializeField] private Color colour2;

    private void Start() {
        manaBar.fillAmount = 0;

        manaBar.color = colour2;
    }

    private void OnEnable() {
        CastSpell.Instance.OnManaChanged += CastSpell_OnManaChanged;
    }

    private void OnDisable() {
        CastSpell.Instance.OnManaChanged -= CastSpell_OnManaChanged;
    }

    private void CastSpell_OnManaChanged(float value) {
        manaBar.fillAmount = value;

        if (manaBar.fillAmount <= 0.5f) manaBar.color = colour2;
    }

    private void Update() {
        if (manaBar.fillAmount >= 0.5f) {

            float t = Mathf.PingPong(Time.time, duration) / duration;

            manaBar.color = Color.Lerp(colour1, colour2, t);
        }
    }
}
