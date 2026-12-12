
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Mid_KunaiBlade : MonoBehaviour
{
    private Mesh generatedMesh;

    void OnEnable()
    {
        CreateMesh();
    }

    void CreateMesh()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null)
            return;

        Mesh mesh = new Mesh();
        mesh.name = "Kunai 3D Blade";

        // X: 좌우, Y: 두께, Z: 칼날 길이
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(0f, 0f, 0.5f),       // 0 칼끝
            new Vector3(-0.14f, 0f, 0.05f),  // 1 왼쪽 날
            new Vector3(0.14f, 0f, 0.05f),   // 2 오른쪽 날

            new Vector3(0f, 0.055f, 0.08f), // 3 윗면 중심
            new Vector3(0f, -0.055f, 0.08f) // 4 아랫면 중심
        };

        // 윗면, 아랫면, 뒤쪽을 삼각형으로 구성
        int[] triangles = new int[]
        {
            // 윗면
            0, 1, 3,
            0, 3, 2,

            // 아랫면
            0, 4, 1,
            0, 2, 4,

            // 뒤쪽 면
            1, 4, 3,
            2, 3, 4
        };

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
