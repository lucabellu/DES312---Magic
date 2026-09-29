using System.Collections.Generic;
using UnityEngine;

public class CastSpell : MonoBehaviour
{
    [SerializeField] private SpellCastRecognizer spellCastRecognizer;
    [SerializeField] private GameObject fireballProjectile;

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
                Fireball(power);
                break;
        }
    }

    Transform GetClosestEnemy(List<Transform> enemies) {
        Transform bestTarget = null;
        float closestDistanceSqr = Mathf.Infinity;
        Vector3 currentPosition = transform.position;
        foreach (Transform potentialTarget in enemies) {
            Vector3 directionToTarget = potentialTarget.transform.position - currentPosition;
            float dSqrToTarget = directionToTarget.sqrMagnitude;
            if (dSqrToTarget < closestDistanceSqr) {
                closestDistanceSqr = dSqrToTarget;
                bestTarget = potentialTarget.transform;
            }
        }

        return bestTarget;
    }

    private void Fireball(float power) {

        if (EnemySpawner.Instance.Enemies.Count == 0) return;

        GameObject fireballProjectile = Instantiate(this.fireballProjectile, transform.position, Quaternion.identity);
        Fireball fireball = fireballProjectile.GetComponent<Fireball>();
        fireball.power = power;
        fireball.target = GetClosestEnemy(EnemySpawner.Instance.Enemies);
    }
}
