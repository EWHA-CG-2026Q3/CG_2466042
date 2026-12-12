/*
 * 스크립트: Mid_ShurikenMesh.cs
 * 목적: 반복문을 이용하여 네 갈래 수리검 메시 직접 생성
 *
 * 1. 중심 정점 1개 + 바깥쪽 정점 8개 = 총 9개
 * 2. 첫 번째 for문: 45도 간격으로 바깥쪽 정점 생성
 * 3. 큰 반지름과 작은 반지름을 번갈아 적용하여 날 형태 구현
 * 4. 두 번째 for문: 중심과 바깥쪽 정점을 연결해 삼각형 8개 생성
 * 5. 완성한 정점과 삼각형 정보를 Mesh에 적용
 */


using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Mid_ShurikenMesh : MonoBehaviour
{
    public float outerRadius = 1f;
    public float innerRadius = 0.35f;

    private Mesh generatedMesh;

    void OnEnable()
    {
        CreateMesh();
    }

    void OnValidate()
    {
        // Inspector에서 값을 바꾸면 메시 다시 생성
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

        Mesh mesh = new Mesh();
        mesh.name = "Shuriken Mesh";

        // 중심 정점 1개 + 바깥쪽 정점 8개 = 총 9개
        // 삼각형 8개 × 인덱스 3개 = 총 24개
        Vector3[] vertices = new Vector3[9];
        int[] triangles = new int[24];

        // 중심 정점
        vertices[0] = Vector3.zero;

        // 첫 번째 for문: 수리검의 바깥쪽 정점 8개 생성
        // 45도 간격으로 정점을 배치하고, 큰 반지름과 작은 반지름을 번갈아 적용하여 네 갈래 날을 만듦
        // sin, cos을 이용해 각 정점의 x, y 좌표 계산
        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI / 4f;

            float radius = (i % 2 == 0)
                ? outerRadius
                : innerRadius;

            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            vertices[i + 1] = new Vector3(x, y, 0);
        }

        // 두 번째 for문: 중심 정점과 인접한 바깥쪽 정점 2개를 연결하여 삼각형 8개 생성
        // 나머지 연산자(%)를 이용해 마지막 정점과 첫 번째 바깥쪽 정점을 연결
        for (int i = 0; i < 8; i++)
        {
            int index = i * 3;

            triangles[index] = 0;
            triangles[index + 1] = i + 1;
            triangles[index + 2] = ((i + 1) % 8) + 1;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;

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
