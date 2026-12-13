
using UnityEngine;
using UnityEngine.InputSystem;

public class Final_Crosshair : MonoBehaviour
{
    [SerializeField] private float size = 10f;
    [SerializeField] private float gap = 4f;
    [SerializeField] private float thickness = 2f;
    [SerializeField] private Color color = Color.white;

    private bool showAim = false;
    public bool IsAimVisible => showAim;

    void Update()
    {
        // Tab 키로 조준점 표시 및 숨기기
        if (Keyboard.current != null &&
            Keyboard.current.tabKey.wasPressedThisFrame)
        {
            showAim = !showAim;
        }
    }

    void OnGUI()
    {
        if (!showAim)
            return;

        // 화면 중앙 좌표
        float x = Screen.width / 2f;
        float y = Screen.height / 2f;

        Color previousColor = GUI.color;
        GUI.color = color;

        // 왼쪽
        GUI.DrawTexture(
            new Rect(x - gap - size,
                     y - thickness / 2f,
                     size, thickness),
            Texture2D.whiteTexture);

        // 오른쪽
        GUI.DrawTexture(
            new Rect(x + gap,
                     y - thickness / 2f,
                     size, thickness),
            Texture2D.whiteTexture);

        // 위쪽
        GUI.DrawTexture(
            new Rect(x - thickness / 2f,
                     y - gap - size,
                     thickness, size),
            Texture2D.whiteTexture);

        // 아래쪽
        GUI.DrawTexture(
            new Rect(x - thickness / 2f,
                     y + gap,
                     thickness, size),
            Texture2D.whiteTexture);

        GUI.color = previousColor;
    }
}
