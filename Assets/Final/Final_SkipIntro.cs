
/*
 * 스크립트: Final_SkipIntro.cs
 * 목적: Enter 키 입력 시 다음 카메라 시점으로 전환
 * LabelCamera → ShotCamera → SceneWalker
 */

using UnityEngine;
using UnityEngine.InputSystem;

public class Final_SkipIntro : MonoBehaviour
{
    [SerializeField] private UnityEngine.GameObject labelCamera;
    [SerializeField] private UnityEngine.GameObject shotCamera;
    [SerializeField] private UnityEngine.GameObject sceneWalker;
    [SerializeField] private Final_ShurikenTransform shuriken;

    void Update()
    {
        if (sceneWalker.activeSelf || Keyboard.current == null)
            return;

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            // 라벨 소개 → 카메라 순회
            if (labelCamera.activeSelf)
            {
                labelCamera.SetActive(false);
                shotCamera.SetActive(true);
            }

            // 카메라 순회 → 자유 탐색
            else if (shotCamera.activeSelf)
            {
                shotCamera.SetActive(false);

                if (shuriken != null)
                    shuriken.EnableManualMode();

                sceneWalker.SetActive(true);
            }
        }
    }

    void OnGUI()
    {
        if (sceneWalker.activeSelf)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.label);

        style.fontSize = 18;
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.MiddleRight;

        GUI.Label(
            new Rect(Screen.width - 320,
                     Screen.height - 45, 300, 30),
            "Press Enter to Skip",
            style
        );
    }
}
