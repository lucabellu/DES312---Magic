using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    public static CustomCursor Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        Cursor.visible = false;
    }

    [SerializeField] private RectTransform customCursor;

    private void Update() {
        Vector2 localPoint;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(customCursor.parent as RectTransform, Input.mousePosition, null, out localPoint);
        customCursor.anchoredPosition = localPoint;
    }
}
