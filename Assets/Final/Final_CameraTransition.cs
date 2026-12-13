/*
 * 스크립트: Final_CameraTransition.cs
 * 목적: 곡선 카메라 이동 완료 후 플레이어 시점으로 전환
 */

using UnityEngine;
using UnityEngine.Splines;

public class Final_CameraTransition : MonoBehaviour
{
    [SerializeField] private UnityEngine.GameObject sceneWalker;
    [SerializeField] private Final_ShurikenTransform shuriken;

    private SplineAnimate splineAnimate;

    void Awake()
    {
        splineAnimate = GetComponent<SplineAnimate>();
    }

    void OnEnable()
    {
        splineAnimate.Completed += SwitchToPlayer;
    }

    void OnDisable()
    {
        splineAnimate.Completed -= SwitchToPlayer;
    }

    // 곡선 경로 이동 완료 후 플레이어 시점으로 전환
    void SwitchToPlayer()
    {
        if (sceneWalker == null)
            return;

        // 수리검을 수동 발사 모드로 변경
        if (shuriken != null)
            shuriken.EnableManualMode();

        // 플레이어 활성화 및 자동 카메라 비활성화
        sceneWalker.SetActive(true);
        gameObject.SetActive(false);
    }
}