using System;
using System.Collections.Generic;
using UnityEngine;

public class StrokeInput : MonoBehaviour {
    public event Action<List<Vector2>> StrokeCompleted;

    public List<Vector2> currentStroke { get; private set; } = new List<Vector2>();
    public bool isDrawing { get; private set; }

    [SerializeField] private float minPointDistance = 2f;

    void Update() {
        if (Input.GetMouseButtonDown(0)) {
            isDrawing = true;
            currentStroke.Clear();
            currentStroke.Add(Input.mousePosition);
        } else if (Input.GetMouseButton(0) && isDrawing) {
            Vector2 point = Input.mousePosition;
            if (Vector2.Distance(point, currentStroke[currentStroke.Count - 1]) >= minPointDistance) {
                currentStroke.Add(point);
            }
        } else if (Input.GetMouseButtonUp(0) && isDrawing) {
            isDrawing = false;
            StrokeCompleted?.Invoke(new List<Vector2>(currentStroke));
        }
    }
}