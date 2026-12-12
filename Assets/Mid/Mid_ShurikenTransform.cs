/*
 * 스크립트: Mid_ShurikenTransform.cs
 * 목적: 수리검이 표적을 향해 이동하면서 Z축으로 회전하는 애니메이션
 *
 * 1. 시작 위치와 표적 위치를 이용해 이동 방향과 거리 계산
 * 2. 거리 / 이동 속도로 도착 시간 계산
 * 3. 이동 행렬 T와 회전 행렬 R 생성
 * 4. T × R로 행렬 합성 후 Transform에 적용
 * 5. 표적 도착 시 이동과 회전 정지
 * 6. 타이머와 나머지 연산자로 시작 위치로 돌아가 반복
 *
 * ※ 실제 충돌 판정이 아닌 시간 계산 기반 애니메이션
 */


using UnityEngine;

public class Mid_ShurikenTransform : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float moveSpeed = 3f; // 초당 이동 거리
    [SerializeField] private float rotateSpeed = 360f; // 초당 회전 각도
    [SerializeField] private float waitTime = 1f; // 표적 도착 후 대기 시간

    private Vector3 startPosition;
    private Quaternion startRotation;
    private float timer;

    void Start()
    {
        // 수리검의 초기 위치와 회전값 저장
        startPosition = transform.position;
        startRotation = transform.rotation;
        timer = 0f;
    }

    void Update()
    {
        if (target == null)
            return;

        // 시작점에서 표적 중심까지 이동
        // [1] 이동 방향 및 거리 계산
        Vector3 direction = target.position - startPosition;    // 표적 위치 - 시작 위치 = 이동 방향 벡터
        float distance = direction.magnitude;

        if (distance < 0.001f)
            return;

        float travelTime = distance / moveSpeed;    // 거리 ÷ 이동 속도 = 표적까지 이동하는 시간
        float cycleTime = travelTime + waitTime;      // 이동 시간 + 대기 시간 = 애니메이션 한 주기

        // 이동과 대기 반복
        timer += Time.deltaTime;    // deltaTime으로 매 프레임 경과 시간을 누적
        float currentTime = timer % cycleTime;    // 나머지 연산자(%)로 한 주기가 끝나면 다시 처음부터 시작

        float t = Mathf.Clamp01(currentTime / travelTime);      // 이동 진행도를 0~1 사이로 제한

        // 이동 행렬
        Vector3 translation = direction * t;
        Matrix4x4 T = Matrix4x4.Translate(translation);

        // 회전 행렬
        float angle = rotateSpeed * Mathf.Min(currentTime, travelTime);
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
    }
}
