/*
 * 스크립트: Mid_TargetMesh.cs
 * 목적: 반복문과 삼각함수를 이용한 원형 표적 메시 생성
 *
 * 1. 중심 정점 1개 + 둘레 정점 24개 = 총 25개
 * 2. 첫 번째 for문: sin, cos으로 원 둘레 정점 및 UV 좌표 생성
 * 3. 두 번째 for문: 중심과 둘레 정점을 연결해 삼각형 24개 생성
 * 4. UV 좌표를 이용해 표적 이미지 텍스처 적용
 * 5. 정점과 삼각형 정보를 Mesh에 적용
 *
 * ※ segments 기본값 24 기준
 */


using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Mid_TargetMesh : MonoBehaviour
{
    [SerializeField] private int segments = 24;
    [SerializeField] private float radius = 0.8f;

    private Mesh generatedMesh;

    void OnEnable()
    {
        CreateMesh();
    }

    void OnValidate()
    {
        if (isActiveAndEnabled)
        {
            CreateMesh();
        }
    }

    void CreateMesh()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null)
            return;

        // segments는 원을 몇 개의 구간으로 나눌지 결정 (기본값 24)
        // 중심 정점 1개 + 원 둘레 정점 24개 = 총 25개의 정점
        // 삼각형 24개 × 인덱스 3개 = 총 72개의 인덱스
        int count = Mathf.Max(3, segments);

        Mesh mesh = new Mesh();
        mesh.name = "Target Mesh";

        Vector3[] vertices = new Vector3[count + 1];
        int[] triangles = new int[count * 3];
        Vector2[] uvs = new Vector2[count + 1]; // 추가

        // 가운데 정점
        vertices[0] = Vector3.zero;
        uvs[0] = new Vector2(0.5f, 0.5f); // 추가 - 텍스처의 중심에 해당하는 UV 좌표 (0.5, 0.5) 설정

        // 반복문으로 원 둘레의 정점 24개 생성
        // 원 한 바퀴(360도)를 24등분하여 일정한 각도 간격으로 정점 배치
        // sin, cos으로 각 정점의 X, Y좌표 계산
        for (int i = 0; i < count; i++)
        {
            float angle = 2f * Mathf.PI * i / count;

            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            vertices[i + 1] = new Vector3(x, y, 0f);

            // 추가: 텍스처 UV 좌표 계산
            // 삼각함수의 결과(-1~1)를 UV 좌표 범위(0~1)로 변환
            // 표적 텍스처가 원형 메시의 중심에 맞도록 배치
            uvs[i + 1] = new Vector2(
                (Mathf.Cos(angle) + 1f) * 0.5f,
                (Mathf.Sin(angle) + 1f) * 0.5f
            );
        }

        // 삼각형 생성
        // 중심 정점과 인접한 원 둘레 정점 2개를 연결
        // for문을 24번 반복하여 총 24개의 삼각형 생성
        // 나머지 연산자(%)로 마지막 정점과 첫 번째 둘레 정점을 연결
        for (int i = 0; i < count; i++)
        {
            int index = i * 3;

            triangles[index] = 0;
            triangles[index + 1] = i + 1;
            triangles[index + 2] = ((i + 1) % count) + 1;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs; // 추가

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        Mesh oldMesh = generatedMesh;
        generatedMesh = mesh;

        meshFilter.sharedMesh = generatedMesh;

        if (oldMesh != null)
        {
            if (Application.IsPlaying(gameObject))
                Destroy(oldMesh);
            else
                DestroyImmediate(oldMesh);
        }
    }

    void OnDisable()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (meshFilter != null &&
            meshFilter.sharedMesh == generatedMesh)
        {
            meshFilter.sharedMesh = null;
        }

        if (generatedMesh != null)
        {
            if (Application.IsPlaying(gameObject))
                Destroy(generatedMesh);
            else
                DestroyImmediate(generatedMesh);

            generatedMesh = null;
        }
    }
}
