using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_ShurikenMesh : MonoBehaviour
{
    [Header("Shuriken Settings")]
    [SerializeField] private float outerRadius = 0.4f;
    [SerializeField] private float innerRadius = 0.14f;

    [Header("Thickness Settings")]
    [SerializeField, Min(0.001f)]
    private float thickness = 0.15f;

    [SerializeField, Min(0.001f)]
    private float edgeThickness = 0.02f;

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
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        // 앞면과 뒷면의 외곽 정점
        Vector3[] front = new Vector3[8];
        Vector3[] back = new Vector3[8];

        float halfThickness = thickness * 0.5f;
        float halfEdge = Mathf.Min(
            edgeThickness, thickness) * 0.5f;

        // 반지름을 번갈아 적용하여 4날 수리검 생성
        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI / 4f;

            float radius = (i % 2 == 0)
                ? outerRadius : innerRadius;

            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            front[i] = new Vector3(x, y, halfEdge);
            back[i] = new Vector3(x, y, -halfEdge);
        }

        // 중앙 부분을 볼록하게 생성
        Vector3 frontCenter =
            new Vector3(0, 0, halfThickness);

        Vector3 backCenter =
            new Vector3(0, 0, -halfThickness);

        for (int i = 0; i < 8; i++)
        {
            int next = (i + 1) % 8;

            // 앞면
            AddTriangle(
                frontCenter, front[i], front[next],
                vertices, triangles);

            // 뒷면
            AddTriangle(
                backCenter, back[next], back[i],
                vertices, triangles);

            // 앞면과 뒷면 사이의 옆면
            AddTriangle(
                back[i], back[next], front[next],
                vertices, triangles);

            AddTriangle(
                back[i], front[next], front[i],
                vertices, triangles);
        }

        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "Final_Shuriken";
            mesh.hideFlags = HideFlags.DontSave;
        }

        mesh.Clear();

        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    // 면마다 정점을 분리하여 각진 금속 표면 표현
    private void AddTriangle(
        Vector3 a, Vector3 b, Vector3 c,
        List<Vector3> vertices,
        List<int> triangles)
    {
        int start = vertices.Count;

        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);

        triangles.Add(start);
        triangles.Add(start + 1);
        triangles.Add(start + 2);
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