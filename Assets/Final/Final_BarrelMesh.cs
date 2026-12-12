
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_BarrelMesh : MonoBehaviour
{
    [Header("Barrel Settings")]
    [SerializeField, Min(3)] private int segments = 8;
    [SerializeField, Min(0.01f)] private float height = 1.0f;
    [SerializeField, Min(0.01f)] private float radius = 0.45f;
    [SerializeField, Range(0.1f, 1f)]
    private float edgeRatio = 0.8f;

    [Header("Metal Band Settings")]
    [SerializeField, Range(0.02f, 0.15f)]
    private float bandWidth = 0.08f;

    [SerializeField, Min(0.001f)]
    private float bandThickness = 0.015f;

    private Mesh mesh;
    private bool dirty = true;

    private void OnEnable()
    {
        dirty = true;
    }

    private void OnValidate()
    {
        dirty = true;
    }

    private void Update()
    {
        if (dirty || mesh == null)
        {
            GenerateMesh();
            dirty = false;
        }
    }

    private void GenerateMesh()
    {
        int n = Mathf.Max(3, segments);

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        // 금속 띠용 삼각형 목록
        List<int> metalTriangles = new List<int>();

        // 높이별 반지름 비율
        // 위아래는 좁고 중앙은 볼록하게 생성
        float[] radiusRatios =
        {
            edgeRatio,
            Mathf.Lerp(edgeRatio, 1f, 0.75f),
            1f,
            Mathf.Lerp(edgeRatio, 1f, 0.75f),
            edgeRatio
        };

        int levels = radiusRatios.Length - 1;

        // 나무통 몸통 생성
        for (int j = 0; j < levels; j++)
        {
            float y0 = height * j / levels;
            float y1 = height * (j + 1) / levels;

            float r0 = radius * radiusRatios[j];
            float r1 = radius * radiusRatios[j + 1];

            for (int i = 0; i < n; i++)
            {
                float a0 = 2f * Mathf.PI * i / n;
                float a1 = 2f * Mathf.PI * (i + 1) / n;

                // 사각형 면마다 정점 4개를 새로 생성
                Vector3 p0 = GetPoint(a0, y0, r0);
                Vector3 p1 = GetPoint(a0, y1, r1);
                Vector3 p2 = GetPoint(a1, y1, r1);
                Vector3 p3 = GetPoint(a1, y0, r0);

                int start = vertices.Count;

                vertices.Add(p0);
                vertices.Add(p1);
                vertices.Add(p2);
                vertices.Add(p3);

                // 사각형을 삼각형 2개로 구성
                triangles.Add(start);
                triangles.Add(start + 1);
                triangles.Add(start + 2);

                triangles.Add(start);
                triangles.Add(start + 2);
                triangles.Add(start + 3);

                // 원주와 높이에 따라 UV 설정
                float u0 = (float)i / n;
                float u1 = (float)(i + 1) / n;

                float v0 = (float)j / levels;
                float v1 = (float)(j + 1) / levels;

                uvs.Add(new Vector2(v0, u0));
                uvs.Add(new Vector2(v1, u0));
                uvs.Add(new Vector2(v1, u1));
                uvs.Add(new Vector2(v0, u1));
            }
        }

        // 나무통의 윗면과 아랫면 생성
        float capRadius = radius * edgeRatio;

        for (int i = 0; i < n; i++)
        {
            float a0 = 2f * Mathf.PI * i / n;
            float a1 = 2f * Mathf.PI * (i + 1) / n;

            Vector2 uv0 = new Vector2(
                Mathf.Cos(a0) * 0.5f + 0.5f,
                Mathf.Sin(a0) * 0.5f + 0.5f
            );

            Vector2 uv1 = new Vector2(
                Mathf.Cos(a1) * 0.5f + 0.5f,
                Mathf.Sin(a1) * 0.5f + 0.5f
            );

            // 윗면
            int top = vertices.Count;

            vertices.Add(new Vector3(0, height, 0));
            vertices.Add(GetPoint(a1, height, capRadius));
            vertices.Add(GetPoint(a0, height, capRadius));

            triangles.Add(top);
            triangles.Add(top + 1);
            triangles.Add(top + 2);

            uvs.Add(new Vector2(0.5f, 0.5f));
            uvs.Add(uv1);
            uvs.Add(uv0);

            // 아랫면
            int bottom = vertices.Count;

            vertices.Add(Vector3.zero);
            vertices.Add(GetPoint(a0, 0, capRadius));
            vertices.Add(GetPoint(a1, 0, capRadius));

            triangles.Add(bottom);
            triangles.Add(bottom + 1);
            triangles.Add(bottom + 2);

            uvs.Add(new Vector2(0.5f, 0.5f));
            uvs.Add(uv0);
            uvs.Add(uv1);
        }

        // 위아래 금속 띠 생성
        float[] bandPositions = { 0.2f, 0.8f };

        foreach (float position in bandPositions)
        {
            float t0 = position - bandWidth * 0.5f;
            float t1 = position + bandWidth * 0.5f;

            float y0 = height * t0;
            float y1 = height * t1;

            float r0 = GetBarrelRadius(t0, radiusRatios);
            float r1 = GetBarrelRadius(t1, radiusRatios);

            for (int i = 0; i < n; i++)
            {
                float a0 = 2f * Mathf.PI * i / n;
                float a1 = 2f * Mathf.PI * (i + 1) / n;

                Vector3 p0 = GetPoint(a0, y0, r0);
                Vector3 p1 = GetPoint(a0, y1, r1);
                Vector3 p2 = GetPoint(a1, y1, r1);
                Vector3 p3 = GetPoint(a1, y0, r0);

                Vector3 q0 = GetPoint(a0, y0, r0 + bandThickness);
                Vector3 q1 = GetPoint(a0, y1, r1 + bandThickness);
                Vector3 q2 = GetPoint(a1, y1, r1 + bandThickness);
                Vector3 q3 = GetPoint(a1, y0, r0 + bandThickness);

                // 금속 띠 바깥쪽
                AddBandQuad(q0, q1, q2, q3,
                    vertices, metalTriangles, uvs);

                // 금속 띠 윗면
                AddBandQuad(p1, p2, q2, q1,
                    vertices, metalTriangles, uvs);

                // 금속 띠 아랫면
                AddBandQuad(p0, q0, q3, p3,
                    vertices, metalTriangles, uvs);
            }
        }

        // 메시 생성 및 적용
        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "Final_Barrel";
            mesh.hideFlags = HideFlags.DontSave;
        }

        mesh.Clear();

        mesh.SetVertices(vertices);

        // 나무 몸통과 금속 띠를 별도의 SubMesh로 구분
        mesh.subMeshCount = 2;

        mesh.SetTriangles(triangles, 0);
        mesh.SetTriangles(metalTriangles, 1);

        mesh.SetUVs(0, uvs);

        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    // 각도, 높이, 반지름을 이용해 원형 정점 계산
    private Vector3 GetPoint(float angle, float y, float r)
    {
        return new Vector3(
            Mathf.Cos(angle) * r,
            y,
            Mathf.Sin(angle) * r
        );
    }

    // 높이에 따른 나무통의 반지름 계산
    private float GetBarrelRadius(float t, float[] ratios)
    {
        float index = Mathf.Clamp01(t) * (ratios.Length - 1);

        int lower = Mathf.FloorToInt(index);
        int upper = Mathf.Min(lower + 1, ratios.Length - 1);

        float blend = index - lower;

        return radius * Mathf.Lerp(
            ratios[lower], ratios[upper], blend);
    }

    // 금속 띠의 사각형 면 생성
    private void AddBandQuad(
        Vector3 p0, Vector3 p1,
        Vector3 p2, Vector3 p3,
        List<Vector3> vertices,
        List<int> triangles,
        List<Vector2> uvs)
    {
        int start = vertices.Count;

        vertices.Add(p0);
        vertices.Add(p1);
        vertices.Add(p2);
        vertices.Add(p3);

        triangles.Add(start);
        triangles.Add(start + 1);
        triangles.Add(start + 2);

        triangles.Add(start);
        triangles.Add(start + 2);
        triangles.Add(start + 3);

        uvs.Add(new Vector2(0, 0));
        uvs.Add(new Vector2(0, 1));
        uvs.Add(new Vector2(1, 1));
        uvs.Add(new Vector2(1, 0));
    }

    private void OnDisable()
    {
        if (mesh == null)
            return;

        MeshFilter filter = GetComponent<MeshFilter>();

        if (filter != null && filter.sharedMesh == mesh)
            filter.sharedMesh = null;

        if (Application.isPlaying)
            Destroy(mesh);
        else
            DestroyImmediate(mesh);

        mesh = null;
    }
}
