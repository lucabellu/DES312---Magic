using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CastSpell : MonoBehaviour
{
    public static CastSpell Instance { get; private set; }

    private void Awake() {
        if (Instance == null)
            Instance = this;

        magicCircle.SetActive(false);

        foreach (SpellType spell in Enum.GetValues(typeof(SpellType))) {
            spellUsageCount[spell] = 0;
        }
    }

    [SerializeField] private SpellCastRecognizer spellCastRecognizer;
    [SerializeField] private GameObject fireballProjectile;
    [SerializeField] private GameObject orbitPrefab;
    [SerializeField] private GameObject followPrefab;
    [SerializeField] private GameObject magicCircle;
    [SerializeField] private float freezeDuration;

    [SerializeField] private Camera camera;

    public List<SpellType> activeScrolls;
    public int maxScrollCount = 4;
    public List<Sprite> scrollSprites;

    public Action<SpellType, ScrollUI> OnScrollChange;

    public bool canSpawnFollowOrb = true;

    private Dictionary<SpellType, int> spellUsageCount = new Dictionary<SpellType, int>();


    private void OnEnable() {
        spellCastRecognizer.SpellCast += SpellCastRecognizer_SpellCast;
    }

    private void OnDisable() {
        spellCastRecognizer.SpellCast -= SpellCastRecognizer_SpellCast;
    }

    public void ChangeScroll(SpellType spellType, ScrollUI scrollUI) {
        
        if (scrollUI == ScrollUI.Add) activeScrolls.Add(spellType);
        else if (scrollUI == ScrollUI.Remove) activeScrolls.Remove(spellType);

        OnScrollChange?.Invoke(spellType, scrollUI); // communicate with UI
    }


    private void SpellCastRecognizer_SpellCast(SpellTemplate spell, float score) {

        if (spell.spellType == SpellType.Heal || spell.spellType == SpellType.Freeze) { // for 1 use consumable scroll spells
            if (!CanCastScrollSpell(spell)) {
                print($"Tried to cast {spell.spellType} without a scroll for it");
                return;
            }
        }

        float power = spell.EvaluatePower(score);
        Debug.Log($"Cast {spell.spellName} at {score} strength");
        ActivateSpell(spell.spellType, power);
    }

    private bool CanCastScrollSpell(SpellTemplate spell) {
        if (activeScrolls.Contains(spell.spellType)) {
            activeScrolls.Remove(spell.spellType);
            OnScrollChange?.Invoke(spell.spellType, ScrollUI.Remove);
            return true;
        }

        return false;
    }

    private void ActivateSpell(SpellType spellType, float power) {

        StartCoroutine(ShowMagicCircle());

        switch (spellType) {
            case SpellType.Fireball:
                Fireball(power);
                break;
            case SpellType.Teleport:
                Teleport();
                break;
            case SpellType.Heal:
                Heal(power);
                break;
            case SpellType.Orbit:
                Orbit(power);
                break;
            case SpellType.Follow:
                if (canSpawnFollowOrb) Follow(power);
                break;
            case SpellType.Freeze:
                Freeze(power);
                break;

        }

        spellUsageCount[spellType]++;
    }

    //discussions.unity.com/t/clean-est-way-to-find-nearest-object-of-many-c/409917/4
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

        if (EnemySpawner.Instance.enemies.Count == 0) return;

        GameObject fireballProjectile = Instantiate(this.fireballProjectile, transform.position, Quaternion.identity);
        Fireball fireball = fireballProjectile.GetComponent<Fireball>();
        fireball.power = power;
        fireball.target = GetClosestEnemy(EnemySpawner.Instance.enemies);
    }

    private void Teleport() {
        transform.position = camera.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(transform.position.x, transform.position.y, 0);
        // add knockback effect
    }

    private void Heal(float power) {
        PlayerMovement.Instance.Heal(10 + power * 10);
    }

    private void Orbit(float power) {
        GameObject orbitPrefab = Instantiate(this.orbitPrefab);
        RotatingOrb orb = orbitPrefab.GetComponent<RotatingOrb>();
        orb.power = power; 
        //add knockback effect
    }

    private void Follow(float power) {
        GameObject followPrefab = Instantiate(this.followPrefab);
        FollowOrb orb = followPrefab.GetComponent<FollowOrb>();
        orb.power = power;
        orb.camera = camera;

        canSpawnFollowOrb = false;
    }

    private void Freeze(float power) {
        foreach (Transform enemy in EnemySpawner.Instance.enemies) {
            enemy.GetComponent<Enemy>().FreezeEnemy(freezeDuration + power * 2);
        }
    }

    private IEnumerator ShowMagicCircle() {
        magicCircle.SetActive(true);
        yield return new WaitForSeconds(.5f);
        magicCircle.SetActive(false);
    }
}

public enum ScrollUI {
    Add,
    Remove,
}
