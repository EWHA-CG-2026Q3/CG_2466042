
/*
 * 스크립트: Final_Footprint.cs
 * 목적: 플레이어 이동에 따른 동적 발자국 데칼 생성
 *
 * 1. 플레이어의 이동 거리 및 방향 계산
 * 2. Raycast로 흙바닥 확인
 * 3. 좌우 발자국을 번갈아 생성
 * 4. 일정 시간 후 페이드아웃 및 제거
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Final_Footprint : MonoBehaviour
{
    [SerializeField] private DecalProjector footprintPrefab;
    [SerializeField] private Collider groundCollider;

    // 발자국 생성 설정
    [SerializeField] private float stepDistance = 0.45f;
    [SerializeField] private float footOffset = 0.12f;
    [SerializeField] private int maxFootprints = 30;

    // 발자국 유지 및 소멸 시간
    [SerializeField] private float lifeTime = 15f;
    [SerializeField] private float fadeTime = 5f;

    private CharacterController controller;
    private Vector3 lastPosition;
    private float movedDistance;
    private bool leftFoot = true;

    private Queue<DecalProjector> footprints =
        new Queue<DecalProjector>();

    void Start()
    {
        controller = GetComponent<CharacterController>();
        lastPosition = transform.position;
    }

    void Update()
    {
        // 플레이어의 수평 이동 거리 계산
        Vector3 movement = transform.position - lastPosition;
        movement.y = 0f;

        lastPosition = transform.position;

        // 공중에서는 발자국 생성 안 함
        if (controller == null || !controller.isGrounded)
        {
            movedDistance = 0f;
            return;
        }

        if (movement.sqrMagnitude < 0.000001f)
            return;

        movedDistance += movement.magnitude;

        // 일정 거리 이동할 때마다 발자국 생성
        if (movedDistance >= stepDistance)
        {
            SpawnFootprint(movement.normalized);
            movedDistance = 0f;
        }
    }

    void SpawnFootprint(Vector3 direction)
    {
        if (footprintPrefab == null || groundCollider == null)
            return;

        // 이동 방향을 기준으로 좌우 위치 계산
        Vector3 right = Vector3.Cross(Vector3.up, direction);

        float offset = leftFoot ? -footOffset : footOffset;

        Vector3 origin = controller.bounds.center;
        origin.y = controller.bounds.min.y + 0.3f;
        origin += right * offset;

        // 아래쪽으로 Raycast
        if (!Physics.Raycast(
            origin, Vector3.down, out RaycastHit hit, 0.8f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
            return;

        // 지정된 흙바닥에서만 발자국 생성
        if (hit.collider != groundCollider)
            return;

        // 이동 방향과 표면 법선에 맞게 회전
        Vector3 forward =
            Vector3.ProjectOnPlane(direction, hit.normal);

        Quaternion rotation =
            Quaternion.LookRotation(-hit.normal, forward);

        // 발끝이 살짝 바깥쪽을 향하도록 회전
        rotation = Quaternion.AngleAxis(
            leftFoot ? -8f : 8f, hit.normal
        ) * rotation;

        Vector3 position = hit.point + hit.normal * 0.04f;

        DecalProjector footprint = Instantiate(
            footprintPrefab, position, rotation
        );

        // 왼발과 오른발의 텍스처 좌우 반전
        footprint.uvScale = new Vector2(
            leftFoot ? 1f : -1f, 1f
        );

        footprint.uvBias = new Vector2(
            leftFoot ? 0f : 1f, 0f
        );

        footprints.Enqueue(footprint);

        leftFoot = !leftFoot;

        // 최대 개수 초과 시 오래된 발자국 제거
        while (footprints.Count > Mathf.Max(1, maxFootprints))
        {
            DecalProjector old = footprints.Dequeue();

            if (old != null)
                Destroy(old.gameObject);
        }

        StartCoroutine(FadeFootprint(footprint));
    }

    IEnumerator FadeFootprint(DecalProjector footprint)
    {
        yield return new WaitForSeconds(lifeTime);

        if (footprint == null)
            yield break;

        float timer = 0f;
        float startOpacity = footprint.fadeFactor;

        // 발자국 서서히 사라지기
        while (timer < fadeTime && footprint != null)
        {
            timer += Time.deltaTime;

            footprint.fadeFactor = Mathf.Lerp(
                startOpacity, 0f, timer / fadeTime
            );

            yield return null;
        }

        if (footprint != null)
            Destroy(footprint.gameObject);
    }
}
