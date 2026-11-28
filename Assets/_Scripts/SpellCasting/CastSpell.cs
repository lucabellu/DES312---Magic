using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CastSpell : MonoBehaviour
{
    public static CastSpell Instance { get; private set; }

    [SerializeField] private SpellCastRecognizer spellCastRecognizer;
    [SerializeField] private GameObject fireballProjectile;
    [SerializeField] private GameObject orbitPrefab;
    [SerializeField] private GameObject followPrefab;
    [SerializeField] private GameObject magicCircle;
    [SerializeField] private GameObject teleportEffect;
    [SerializeField] private float freezeDuration;

    [SerializeField] private Camera camera;

    public List<SpellType> activeScrolls;
    public int maxScrollCount = 4;
    public List<Sprite> scrollSprites;

    public Action<SpellType, ScrollUI> OnScrollChange;

    private int mana;
    [SerializeField] private int maxMana;
    public Action<float> OnManaChanged;
    public Action<bool> OnManaCharged;
    private bool manaCharged = false;
    [SerializeField] private int manaPickupAmount = 10;

    public bool canSpawnFollowOrb = true;

    private Dictionary<SpellType, int> spellUsageCount = new Dictionary<SpellType, int>();
    [SerializeField] private List<SpellThreshold> spellThresholdEntries;
    private Dictionary<SpellType, Vector2> spellUpgradeThresholds;

    [Serializable]
    public struct SpellThreshold {
        public SpellType spellType;
        public Vector2 thresholds;
    }

    public Action<SpellUpgrade, SpellType> OnSpellUpgraded;
    public Action<float, SpellType> OnSpellUsed;

    private float fireballDamage;
    private float orbitDamage;
    private float followDamage;
    private float teleportDamage;
    public int enemiesDefeated;
    private int spellsCast;
    private int spellsFailed;



    private void Awake() {
        if (Instance == null)
            Instance = this;

        magicCircle.SetActive(false);

        foreach (SpellType spell in Enum.GetValues(typeof(SpellType))) {
            spellUsageCount[spell] = 0;
        }

        spellUpgradeThresholds = new Dictionary<SpellType, Vector2>();
        foreach (var entry in spellThresholdEntries) {
            spellUpgradeThresholds[entry.spellType] = entry.thresholds;
        }

        fireballDamage = 0;
        orbitDamage = 0;
        followDamage = 0;
        teleportDamage = 0;
        enemiesDefeated = 0;
        spellsCast = 0;
        spellsFailed = 0;
    }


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


    private void SpellCastRecognizer_SpellCast(SpellTemplate spell, float score, bool success) {

        if (!success) {
            spellsFailed++;
            return;
        }


        if (spell.spellType == SpellType.Heal || spell.spellType == SpellType.Freeze) { // for 1 use consumable scroll spells
            if (!CanCastScrollSpell(spell)) {
                print($"Tried to cast {spell.spellType} without a scroll for it");
                return;
            }
        }

        if (!canSpawnFollowOrb && spell.spellType == SpellType.Follow) return;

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

        spellsCast++;

        StartCoroutine(ShowMagicCircle());

        spellUsageCount[spellType]++;

        CheckSpellUpgrade(spellType);

        switch (spellType) {
            case SpellType.Fireball:
                CastFireball(power);
                break;
            case SpellType.Teleport:
                Teleport(power);
                break;
            case SpellType.Heal:
                Heal(power);
                break;
            case SpellType.Orbit:
                Orbit(power);
                break;
            case SpellType.Follow:
                Follow(power);
                break;
            case SpellType.Freeze:
                Freeze(power);
                break;

        }

    }

    private void CastFireball(float power) {

        if (EnemySpawner.Instance.enemies.Count == 0) return;

        SpellUpgrade tier = GetUpgradeType(SpellType.Fireball);

        Transform closestEnemy = GetClosestEnemy(EnemySpawner.Instance.enemies);

        if (tier == SpellUpgrade.Base) {
            SpawnFireball(power, GetClosestEnemy(EnemySpawner.Instance.enemies), true, tier != SpellUpgrade.Base, manaCharged);
        } else {

            Transform randomEnemy = EnemySpawner.Instance.enemies[UnityEngine.Random.Range(0, EnemySpawner.Instance.enemies.Count)];

            bool manaPowered = manaCharged; //so it is applied to both

            SpawnFireball(power, GetClosestEnemy(EnemySpawner.Instance.enemies), tier == SpellUpgrade.Upgrade1, tier != SpellUpgrade.Base, manaPowered);
            SpawnFireball(power, randomEnemy, tier == SpellUpgrade.Upgrade1, tier != SpellUpgrade.Base, manaPowered);
            SpawnFireball(power, randomEnemy, tier == SpellUpgrade.Upgrade1, tier != SpellUpgrade.Base, manaPowered);
        }
    }

    private void SpawnFireball(float power, Transform target, bool destroyOnHit, bool upgraded, bool manaPowered) {
        GameObject fireballProjectile = Instantiate(this.fireballProjectile, transform.position, Quaternion.identity);
        Fireball fireball = fireballProjectile.GetComponent<Fireball>();
        fireball.power = power;
        fireball.target = target;
        fireball.destroyOnHit = destroyOnHit;
        fireball.speed = upgraded ? 5 : 3;

        if (manaPowered) UsePowerAttack(fireball);
    }

    private void Teleport(float power) {

        SpellUpgrade tier = GetUpgradeType(SpellType.Teleport);

        transform.position = camera.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(transform.position.x, transform.position.y, 0);

        if (tier == SpellUpgrade.Base) {
            AreaAffect(transform.position, power, 10, false);
        } else {
            AreaAffect(transform.position, power, 15, tier == SpellUpgrade.Upgrade2);
        }
    }

    private void AreaAffect(Vector3 position, float power, float radius, bool freeze) {

        float damage;
        float freezeDuration;

        if (manaCharged) {
            damage = 20f;
            freezeDuration = 2f;
            ChangeMana(false);
        } else {
            damage = 10f;
            freezeDuration = 1f;
        }

        StartCoroutine(TeleportEffect());

        Collider2D[] enemyColiders = Physics2D.OverlapCircleAll(position, radius);
        foreach (Collider2D colider in enemyColiders) {
            if (colider.TryGetComponent<Enemy>(out Enemy enemy)) {
                if (freeze) {
                    enemy.ApplyKnockback(transform.position, 6f);
                    enemy.FreezeEnemy(freezeDuration, false);
                    enemy.OnDamaged(damage);
                    CastSpell.Instance.UpdateStat(SpellType.Teleport, damage);
                } else {
                    enemy.OnDamaged(damage);
                    CastSpell.Instance.UpdateStat(SpellType.Teleport, damage);
                }
            }
        }
    }

    private IEnumerator TeleportEffect() {
        teleportEffect.SetActive(true);

        yield return new WaitForSeconds(0.25f);
        
        teleportEffect.SetActive(false);
    }

    private void Heal(float power) {

        if (manaCharged) {
            PlayerMovement.Instance.Heal(10 + power * 20);
            ChangeMana(false);
        } else {
            PlayerMovement.Instance.Heal(10 + power * 10);
        }
    }

    private void Orbit(float power) {

        SpellUpgrade tier = GetUpgradeType(SpellType.Orbit);

        bool manaPowered = manaCharged;

        SpawnOrbit(power, false, tier != SpellUpgrade.Base, manaPowered);

        if (tier == SpellUpgrade.Upgrade2) {
            SpawnOrbit(power, true, true, manaPowered);
        }
    }

    private void SpawnOrbit(float power, bool reverse, bool applyKnockback, bool manaPowered) {
        GameObject orbitPrefab = Instantiate(this.orbitPrefab);
        RotatingOrb orb = orbitPrefab.GetComponent<RotatingOrb>();
        orb.power = power;
        orb.reverseDirection = reverse;
        orb.knockbackEnemy = applyKnockback;

        if (manaPowered) UsePowerAttack(orb);
    }

    private void Follow(float power) {

        SpellUpgrade tier = GetUpgradeType(SpellType.Follow);

        GameObject followPrefab = Instantiate(this.followPrefab);
        FollowOrb orb = followPrefab.GetComponent<FollowOrb>();
        orb.power = power;
        orb.camera = camera;

        orb.maxSpeed = tier == SpellUpgrade.Base ? 15 : 40;
        orb.lifeTime = tier == SpellUpgrade.Base ? 7 : 10;

        if (tier == SpellUpgrade.Upgrade2) PlayerMovement.Instance.SetMoveSpeed(true);

        canSpawnFollowOrb = false;

        if (manaCharged) UsePowerAttack(orb);
    }

    private void Freeze(float power) {
        foreach (Transform enemy in EnemySpawner.Instance.enemies) {

            if (manaCharged) {
                enemy.GetComponent<Enemy>().FreezeEnemy(freezeDuration * 2 + power * 2, true);
                ChangeMana(false);
            } else {
                enemy.GetComponent<Enemy>().FreezeEnemy(freezeDuration + power * 2, false);
            }
            
        }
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

    private SpellUpgrade GetUpgradeType(SpellType spell) {
        int spellUsage = spellUsageCount[spell];
        Vector2 thresholds = spellUpgradeThresholds[spell];

        if (spellUsage < thresholds.x) {

            float progress = spellUsage / thresholds.x;
            OnSpellUsed?.Invoke(progress, spell);

            return SpellUpgrade.Base;
        }

        if (spellUsage < thresholds.y) {

            float progress = (spellUsage - thresholds.x) / (thresholds.y - thresholds.x);
            OnSpellUsed?.Invoke(progress, spell);

            return SpellUpgrade.Upgrade1;
        }

        return SpellUpgrade.Upgrade2;
    }

    private void CheckSpellUpgrade(SpellType spellType) {
        int spellUsage = spellUsageCount[spellType];
        Vector2 thresholds = spellUpgradeThresholds[spellType];

        if (spellUsage == thresholds.x) {
            OnSpellUpgraded?.Invoke(SpellUpgrade.Upgrade1, spellType);
        }

        if (spellUsage == thresholds.y) {
            OnSpellUpgraded?.Invoke(SpellUpgrade.Upgrade2, spellType);
            OnSpellUsed?.Invoke(1f, spellType); //set to full on max upgrade
        }
    }

    private IEnumerator ShowMagicCircle() {
        magicCircle.SetActive(true);
        yield return new WaitForSeconds(.5f);
        magicCircle.SetActive(false);
    }

    public void UpdateStat(SpellType stat, float amount) {
        switch (stat) {
            case SpellType.Fireball:
                fireballDamage += amount;
                break;
            case SpellType.Orbit:
                orbitDamage += amount;
                break;
            case SpellType.Follow:
                followDamage += amount;
                break;
            case SpellType.Teleport:
                teleportDamage += amount; 
                break;
        }
    }

    public GameStats Stats() {
        GameStats stats = new GameStats();
        stats.timeElapsed = TimeTracker.Instance.timeElapsed;
        stats.fireballDamage = (int)fireballDamage;
        stats.orbitDamage = (int)orbitDamage;
        stats.followDamage = (int)followDamage;
        stats.teleportDamage = (int)teleportDamage;
        stats.totalDamage = (int)fireballDamage + (int)orbitDamage + (int)followDamage + (int)teleportDamage;
        stats.enemiesDefeated = enemiesDefeated;
        stats.spellsCast = spellsCast;
        stats.spellsFailed = spellsFailed;

        return stats;
    }

    public void ChangeMana(bool increase) {
        if (increase) {
            mana = Mathf.Min(maxMana, mana += manaPickupAmount);
            if (mana >= 100) { 
                manaCharged = true;
                OnManaCharged?.Invoke(true);
            }
        } else {
            mana = Mathf.Max(0, mana -= 100);
            manaCharged = false;
            OnManaCharged?.Invoke(false);
        }

        OnManaChanged?.Invoke(mana*0.005f);
    }

    public bool ManaMaxed() {
        return mana == maxMana;
    }

    public void UsePowerAttack(SpellBase spellBase) {
        spellBase.isManaPowered = true;
        spellBase.transform.GetComponentInChildren<SpriteRenderer>().color = Color.purple;
        spellBase.transform.GetComponent<TrailRenderer>().startColor = Color.purple;
        spellBase.transform.GetComponent<TrailRenderer>().endColor = Color.purple;
        ChangeMana(false);
    }
}

public enum ScrollUI {
    Add,
    Remove,
}

public struct GameStats {
    public float timeElapsed;
    public float fireballDamage;
    public float orbitDamage;
    public float followDamage;
    public float teleportDamage;
    public float totalDamage;
    public float enemiesDefeated;
    public int spellsCast;
    public int spellsFailed;
}
