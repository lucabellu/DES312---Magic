using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Spell Template", menuName = "Spells/Spell Template")]
public class SpellTemplate : ScriptableObject {
    public string spellName;
    public string description;
    public SpellType spellType;
    public float spellActivateThreshold;

    public int upgrade1castAmount;
    public int upgrade2castAmount;

    [SerializeField] private AnimationCurve powerCurve = AnimationCurve.Linear(0, 0, 1, 1);

    public float EvaluatePower(float score) {
       return powerCurve.Evaluate(score);
    }

    public List<Vector2> points = new List<Vector2>();
}

public enum SpellType {
    Fireball,
    Teleport,
    Orbit,
    Follow,
    Freeze,
    Heal,
}

public enum SpellUpgrade {
    Base,
    Upgrade1,
    Upgrade2,
}