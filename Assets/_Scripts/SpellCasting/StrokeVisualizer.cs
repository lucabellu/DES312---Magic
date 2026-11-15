using System.Collections.Generic;
using UnityEngine;

public class StrokeVisualizer : MonoBehaviour {
    [SerializeField] private StrokeInput strokeInput;
    [SerializeField] private Camera cam;

    [SerializeField] private Color normalColour;
    [SerializeField] private Color poweredColour;

    private string colourPropertyName = "_Color";

    [SerializeField] private float normalIntensity;
    [SerializeField] private float poweredIntensity;

    private Material material;
    private int colourPropertyID;


    private LineRenderer lineRenderer;

    private void OnEnable() {
        CastSpell.Instance.OnManaCharged += OnManaCharged;
    }

    private void OnDisable() {
        CastSpell.Instance.OnManaCharged -= OnManaCharged;
    }

    private void Awake() {
        lineRenderer = GetComponent<LineRenderer>();
        material = lineRenderer.material;
        colourPropertyID = Shader.PropertyToID(colourPropertyName);
        SetLineColour(false);
    }

    private void Update() {
        if (!strokeInput.isDrawing) {
            lineRenderer.positionCount = 0;
            return;
        }

        List<Vector2> points = strokeInput.currentStroke;
        lineRenderer.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++) {
            Vector3 screenPoint = new Vector3(points[i].x, points[i].y, 5f);
            lineRenderer.SetPosition(i, cam.ScreenToWorldPoint(screenPoint));
        }
    }

    private void OnManaCharged(bool powered) {
        SetLineColour(powered);
    }

    private void SetLineColour(bool powered) {

        float factor;
        Color finalColour;

        if (powered) {

            factor = Mathf.Pow(2f, poweredIntensity);
            finalColour = poweredColour * factor;

            finalColour.a = poweredColour.a;

            material.SetColor(colourPropertyID, finalColour);

            lineRenderer.startColor = poweredColour;
            lineRenderer.endColor = poweredColour;
        } else {

            factor = Mathf.Pow(2f, normalIntensity);
            finalColour = normalColour * factor;

            finalColour.a = normalColour.a;

            material.SetColor(colourPropertyID, finalColour);

            lineRenderer.startColor = normalColour;
            lineRenderer.endColor = normalColour;
        }
    }
}