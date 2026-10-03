using System;
using System.Collections.Generic;
using UnityEngine;

public class SpellCastRecognizer : MonoBehaviour {
    [SerializeField] private StrokeInput strokeInput;
    [SerializeField] private List<SpellTemplate> knownSpells;
    [SerializeField] private float spellActivateThreshold = 0.6f;

    private DollarRecognizer dollarRecognizer;

    private Dictionary<string, SpellTemplate> spellLookup;

    public event Action<SpellTemplate, float> SpellCast;

    private void OnEnable() {
        strokeInput.StrokeCompleted += StrokeInput_StrokeCompleted; ;
    }

    private void OnDisable() {
        strokeInput.StrokeCompleted -= StrokeInput_StrokeCompleted;
    }

    private void Awake() {

        dollarRecognizer = new DollarRecognizer();
        spellLookup = new Dictionary<string, SpellTemplate>();

        SpellTemplate[] spells = Resources.LoadAll<SpellTemplate>("SpellTemplates");

        foreach (SpellTemplate spell in spells) {
            knownSpells.Add(spell);
        }

        foreach ( SpellTemplate spell in knownSpells ) {
            dollarRecognizer.SavePattern(spell.name, spell.points);

            List<Vector2> reversed = new List<Vector2>(spell.points);
            reversed.Reverse();
            dollarRecognizer.SavePattern(spell.name, reversed);


            spellLookup.Add(spell.spellName, spell);
        }
    }

    private void StrokeInput_StrokeCompleted(List<Vector2> obj) {
        DollarRecognizer.Result castResult = dollarRecognizer.Recognize(obj);

        if (castResult.Match == null) return;

        if (castResult.Score <= spellActivateThreshold) {
            //fail effect
            return;
        }

        spellLookup.TryGetValue(castResult.Match.Name, out SpellTemplate spell);

        SpellCast?.Invoke(spell, castResult.Score);
    }
}