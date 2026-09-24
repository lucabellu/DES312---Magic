using System.Collections.Generic;
using UnityEngine;

public class StrokeVisualizer : MonoBehaviour {
    [SerializeField] private StrokeInput strokeInput;
    [SerializeField] private Camera cam;

    private LineRenderer lineRenderer;

    private void Awake() {
        lineRenderer = GetComponent<LineRenderer>();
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
}