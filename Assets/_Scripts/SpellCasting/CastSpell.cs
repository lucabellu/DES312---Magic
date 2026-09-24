using UnityEngine;

public class CastSpell : MonoBehaviour
{
    [SerializeField] private SpellCastRecognizer spellCastRecognizer;

    private void OnEnable() {
        spellCastRecognizer.SpellCast += SpellCastRecognizer_SpellCast;
    }

    private void OnDisable() {
        spellCastRecognizer.SpellCast -= SpellCastRecognizer_SpellCast;
    }

    private void SpellCastRecognizer_SpellCast(SpellTemplate spell, float score) {

        float power = spell.EvaluatePower(score);
        Debug.Log($"Cast {spell.spellName} at {score} strength");
        ActivateSpell(spell.spellType, power);
    }

    private void ActivateSpell(SpellType spellType, float power) {
        switch (spellType) {
            case SpellType.Fireball:
                //spell logic
                break;
        }
    }
}
