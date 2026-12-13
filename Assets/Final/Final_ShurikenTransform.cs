
/*
 * 스크립트: Final_ShurikenTransform.cs
 * 목적: 수리검의 이동 및 회전, 명중 VFX 재생
 * 자동 발사 모드와 마우스 클릭 발사 모드 지원
 *
 * 1. 시작 위치와 표적 위치를 이용해 이동 방향과 거리 계산
 * 2. 거리 / 이동 속도로 도착 시간 계산
 * 3. 이동 행렬 T와 회전 행렬 R 생성
 * 4. T × R로 행렬 합성 후 Transform에 적용
 * 5. 표적 도착 시 이동과 회전 정지
 * 6. 명중 VFX를 한 번 재생
 * 7. 대기 후 시작 위치로 복귀
 *
 * ※ 실제 수리검 충돌이 아닌 시간 계산 기반 애니메이션
 */

using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.InputSystem;

public class Final_ShurikenTransform : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotateSpeed = 360f;
    [SerializeField] private float waitTime = 1f;

    // 명중 효과
    [SerializeField] private VisualEffect hitVFX;

    // 발사 모드 설정
    [SerializeField] private bool autoFire = true;
    [SerializeField] private Collider clickTarget;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private float timer;

    // 발사 및 명중 상태
    private bool isFlying;
    private bool hasHit;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        timer = 0f;
    }

    void Update()
    {
        if (target == null || moveSpeed <= 0f)
            return;

        // 이동 방향 및 거리 계산
        Vector3 direction = target.position - startPosition;
        float distance = direction.magnitude;

        if (distance < 0.001f)
            return;

        // 발사 대기 상태
        if (!isFlying)
        {
            if (autoFire || CheckTargetClick())
            {
                isFlying = true;
                hasHit = false;
                timer = 0f;
            }
            else
            {
                return;
            }
        }

        // 도착 시간 계산
        float travelTime = distance / moveSpeed;

        timer += Time.deltaTime;

        float t = Mathf.Clamp01(timer / travelTime);

        // 이동 행렬
        Vector3 translation = direction * t;
        Matrix4x4 T = Matrix4x4.Translate(translation);

        // 회전 행렬
        float angle = rotateSpeed *
                      Mathf.Min(timer, travelTime);

        Matrix4x4 R = Matrix4x4.Rotate(
            Quaternion.Euler(0f, 0f, angle)
        );

        // 행렬 합성
        Matrix4x4 M = T * R;

        // 이동 및 회전 적용
        transform.position =
            startPosition + M.MultiplyPoint3x4(Vector3.zero);

        transform.rotation =
            startRotation * M.rotation;

        // 표적 도착 시 명중 VFX를 한 번만 재생
        if (t >= 1f && !hasHit)
        {
            if (hitVFX != null)
            {
                hitVFX.SendEvent("OnHit");
            }

            hasHit = true;
        }

        // 대기 시간이 지나면 초기 위치로 복귀
        if (timer >= travelTime + waitTime)
        {
            transform.position = startPosition;
            transform.rotation = startRotation;

            timer = 0f;
            isFlying = false;
            hasHit = false;
        }
    }

    // 마우스로 표적을 클릭했는지 확인
    bool CheckTargetClick()
    {
        if (Mouse.current == null || clickTarget == null)
            return false;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return false;

        Camera cam = Camera.main;

        if (cam == null)
            return false;

        Ray ray = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        return clickTarget.Raycast(
            ray, out RaycastHit hit, 100f
        );
    }
}
