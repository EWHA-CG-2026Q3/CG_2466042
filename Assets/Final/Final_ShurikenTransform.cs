/*
 * 스크립트: Final_ShurikenTransform.cs
 * 목적: 수리검 발사, 행렬 변환, 명중 효과 및 점수 계산
 *
 * [발사 모드]
 * - 자동: 지정된 위치에서 표적 중앙으로 반복 발사
 * - 수동: 카메라 기준 오른쪽 아래에서 조준 위치로 발사
 *
 * [구현 과정]
 * 1. Raycast로 조준 위치 및 명중 점수 계산 (수동)
 * 2. 발사 위치, 이동 방향, 거리 및 도착 시간 계산
 * 3. 이동 진행도에 따른 포물선 높이 계산 (수동)
 * 4. 이동 행렬 T와 회전 행렬 R 생성 및 합성 (T × R)
 * 5. 표적 도착 시 VFX 재생 및 점수 갱신
 * 6. 일정 시간 대기 후 초기 위치로 복귀
 *
 * ※ 수동 모드에서는 발사 대기 중 수리검 숨김
 * ※ 실제 물리 충돌 및 중력이 아닌 시간 계산 기반 애니메이션
 */

using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.InputSystem;

public class Final_ShurikenTransform : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float manualMoveSpeed = 10f;
    [SerializeField] private float rotateSpeed = 360f;
    [SerializeField] private float waitTime = 1f;

    // 명중 효과
    [SerializeField] private VisualEffect hitVFX;

    // 발사 모드
    [SerializeField] private bool autoFire = true;
    [SerializeField] private Collider clickTarget;

    // 표적의 반지름
    [SerializeField] private float targetRadius = 0.5f;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 baseVFXPosition;

    private float timer;
    private bool isFlying;
    private bool hasHit;
    private bool manualShot;

    // 명중 위치 및 점수
    private Vector3 hitOffset;
    private Vector3 hitPosition;
    private int hitScore;
    private int totalScore;
    private int lastScore;

    // 수리검 표시 및 숨기기
    private MeshRenderer shurikenRenderer;

    // 수동 발사 시 카메라 기준 시작 위치
    [SerializeField]
    private Vector3 throwOffset =
        new Vector3(0.25f, -0.25f, 0.6f);

    // 이번 발사의 시작 위치
    private Vector3 shotStartPosition;

    // 수동 발사의 포물선 높이
    [SerializeField] private float arcHeight = 0.3f;

    // 조준점 표시 상태 확인
    [SerializeField] private Final_Crosshair crosshair;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;

        if (hitVFX != null)
            baseVFXPosition = hitVFX.transform.position;

        // 수동 모드에서는 발사 전 수리검 숨기기
        shurikenRenderer = GetComponent<MeshRenderer>();
        shurikenRenderer.enabled = autoFire;
    }

    void Update()
    {
        if (target == null || moveSpeed <= 0f)
            return;

        // 발사 대기
        if (!isFlying)
        {
            if (autoFire)
            {
                // 자동 모드: 기존 중앙 위치
                hitOffset = Vector3.zero;
                hitScore = 0;
            }
            else
            {
                // 수동 모드: 실제 조준 위치
                if (!CheckTargetClick())
                    return;
            }

            hitPosition = target.position + hitOffset;

            manualShot = !autoFire;

            // 발사 모드에 따라 시작 위치 결정
            if (manualShot)
            {
                Camera cam = Camera.main;

                if (cam == null)
                    return;

                // 카메라 오른쪽 아래에서 발사
                shotStartPosition =
                    cam.transform.position
                    + cam.transform.right * throwOffset.x
                    + cam.transform.up * throwOffset.y
                    + cam.transform.forward * throwOffset.z;
            }
            else
            {
                // 자동 모드는 기존 시작 위치 유지
                shotStartPosition = startPosition;
            }

            // 발사 위치로 이동
            transform.position = shotStartPosition;

            isFlying = true;
            hasHit = false;
            timer = 0f;

            // 발사 시 수리검 표시
            shurikenRenderer.enabled = true;
        }

        // 이동 방향 및 거리 계산
        Vector3 direction = hitPosition - shotStartPosition;
        float distance = direction.magnitude;

        if (distance < 0.001f)
        {
            isFlying = false;
            return;
        }

        // 발사 모드에 따른 이동 속도 설정
        float speed = manualShot ? manualMoveSpeed : moveSpeed;
        float travelTime = distance / speed;

        timer += Time.deltaTime;

        float t = Mathf.Clamp01(timer / travelTime);

        // 이동 행렬 T
        Vector3 translation = direction * t;

        // 수동 발사 시 포물선 이동
        if (manualShot)
        {
            translation.y += 4f * arcHeight * t * (1f - t);
        }

        Matrix4x4 T = Matrix4x4.Translate(translation);

        // 회전 행렬 R
        float angle = rotateSpeed *
                      Mathf.Min(timer, travelTime);

        Matrix4x4 R = Matrix4x4.Rotate(
            Quaternion.Euler(0f, 0f, angle)
        );

        // 행렬 합성
        Matrix4x4 M = T * R;

        transform.position =
            shotStartPosition + M.MultiplyPoint3x4(Vector3.zero);

        transform.rotation =
            startRotation * M.rotation;

        // 표적 명중
        if (t >= 1f && !hasHit)
        {
            if (hitVFX != null)
            {
                // 실제 명중 위치에 맞게 VFX 이동
                hitVFX.transform.position =
                    baseVFXPosition + hitOffset;

                hitVFX.SendEvent("OnHit");
            }

            // 수동 발사일 때만 점수 획득
            if (manualShot)
            {
                totalScore += hitScore;
                lastScore = hitScore;
            }

            hasHit = true;
        }

        // 대기 후 초기 위치 복귀
        if (timer >= travelTime + waitTime)
        {
            transform.position = startPosition;
            transform.rotation = startRotation;

            timer = 0f;
            isFlying = false;
            hasHit = false;

            // 수동 모드에서는 다시 수리검 숨기기
            shurikenRenderer.enabled = autoFire;
        }
    }

    bool CheckTargetClick()
    {
        // 조준 모드에서만 수리검 발사 가능
        if (crosshair == null || !crosshair.IsAimVisible)
            return false;

        if (Mouse.current == null || clickTarget == null)
            return false;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return false;

        Camera cam = Camera.main;

        if (cam == null)
            return false;

        // 화면 중앙의 조준점 기준
        Ray ray = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        // 표적 Collider 검사
        if (!clickTarget.Raycast(
            ray, out RaycastHit hit, 100f))
            return false;

        // 명중 위치를 표적의 로컬 좌표로 변환
        Vector3 localHit =
            clickTarget.transform.InverseTransformPoint(
                hit.point
            );

        // 표적 중심으로부터의 거리
        float radius = new Vector2(
            localHit.x, localHit.y
        ).magnitude;

        if (targetRadius <= 0f)
            return false;

        // 원형 표적 바깥쪽은 명중 처리하지 않음
        if (radius > targetRadius)
            return false;

        // 기존 명중 깊이는 유지하고
        // 표적 평면 위에서 위치만 변경
        hitOffset = clickTarget.transform.TransformVector(
            new Vector3(localHit.x, localHit.y, 0f)
        );

        // 명중 위치에 따른 점수 계산
        float ratio = radius / targetRadius;

        if (ratio <= 0.2f)
            hitScore = 10;
        else if (ratio <= 0.4f)
            hitScore = 7;
        else if (ratio <= 0.6f)
            hitScore = 5;
        else if (ratio <= 0.8f)
            hitScore = 3;
        else
            hitScore = 1;

        return true;
    }

    // 수동 발사 모드에서만 점수 표시
    void OnGUI()
    {
        // 수동 모드에서 조준점이 표시될 때만 점수 표시
        if (autoFire || crosshair == null || !crosshair.IsAimVisible)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.label);

        style.fontSize = 24;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.UpperRight;

        GUI.Label(
            new Rect(Screen.width - 280f, 20f, 250f, 40f),
            "SCORE : " + totalScore,
            style
        );

        style.fontSize = 18;
        style.normal.textColor = Color.yellow;

        GUI.Label(
            new Rect(Screen.width - 280f, 60f, 250f, 30f),
            "LAST HIT : +" + lastScore,
            style
        );
    }

    // 자동 발사에서 수동 발사 모드로 전환
    public void EnableManualMode()
    {
        autoFire = false;

        timer = 0f;
        isFlying = false;
        hasHit = false;

        transform.position = startPosition;
        transform.rotation = startRotation;

        // 발사 대기 상태에서 수리검 숨김
        if (shurikenRenderer != null)
            shurikenRenderer.enabled = false;
    }
}
