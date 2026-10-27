using TMPro;
using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI damageText;

    private void Start() {
        Destroy(gameObject, 0.5f);
    }

    public void SetText(float damage) {
        damageText.text = ((int)damage).ToString();
    }

    private void Update() {
        transform.position += new Vector3(0, 0.01f, 0);
        damageText.CrossFadeAlpha(0, 0.5f, false);
    }
}
