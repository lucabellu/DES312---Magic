using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif


public class TemplateCreator : MonoBehaviour {
    [SerializeField] private StrokeInput strokeInput;
    [SerializeField] private string spellNameToSave = "New Spell";

    private List<Vector2> lastStroke;

    private void OnEnable() {
        strokeInput.StrokeCompleted += StrokeInput_StrokeCompleted; ;
    }

    private void OnDisable() {
        strokeInput.StrokeCompleted -= StrokeInput_StrokeCompleted;
    }

    private void StrokeInput_StrokeCompleted(List<Vector2> obj) {
        lastStroke = obj;
    }

    //for buttons
    public void SetSpellNameToSave(string input) {
        spellNameToSave = input;
    }

    public void SaveAsTemplate() {
#if UNITY_EDITOR
        SpellTemplate template = ScriptableObject.CreateInstance<SpellTemplate>();
        template.spellName = spellNameToSave;
        template.points = new List<Vector2>(lastStroke);

        string path = $"Assets/Resources/SpellTemplates/{spellNameToSave}.asset";
        AssetDatabase.CreateAsset(template, path);
        AssetDatabase.SaveAssets();
#endif
    }

    public void ClearStroke() {
        strokeInput.currentStroke.Clear();
    }
}