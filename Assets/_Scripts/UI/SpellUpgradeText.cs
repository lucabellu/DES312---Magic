using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class SpellUpgradeText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI upgradeText;

    private void OnEnable() {
        CastSpell.Instance.OnSpellUpgraded += CastSpell_OnSpellUpgrade;
    }

    private void OnDisable() {
        CastSpell.Instance.OnSpellUpgraded -= CastSpell_OnSpellUpgrade;
    }

    private void CastSpell_OnSpellUpgrade(SpellUpgrade upgrade, SpellType spell) {

        StartCoroutine(ShowSpellUpgradeText(upgrade, spell));
    }

    private IEnumerator ShowSpellUpgradeText(SpellUpgrade upgrade, SpellType spell) {
        GameObject text = upgradeText.gameObject;

        if (upgrade == SpellUpgrade.Upgrade1) upgradeText.text = $"{spell} has been upgraded";
        if (upgrade == SpellUpgrade.Upgrade2) upgradeText.text = $"{spell} has been upgraded to max level";


        text.SetActive(true);

        yield return new WaitForSeconds(3f);

        text.SetActive(false);
    }
}
