
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Mid_BambooLeafMesh : MonoBehaviour
{
    [SerializeField] private float length = 0.45f;
    [SerializeField] private float width = 0.10f;
    [SerializeField] private float bend = 0.025f;

    private Mesh generatedMesh;

    void OnEnable()
    {
        CreateMesh();
    }

    void OnValidate()
    {
        if (isActiveAndEnabled)
            CreateMesh();
    }

    void CreateMesh()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null)
            return;

        Mesh mesh = new Mesh();
        mesh.name = "Bamboo Leaf Mesh";

        // Y축 방향으로 길게 뻗는 잎
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(0f, 0f, 0f),                    // 0 잎 밑부분
            new Vector3(-width / 2f, length * 0.4f, 0f), // 1 왼쪽
            new Vector3(0f, length * 0.5f, -bend),       // 2 중앙
            new Vector3(width / 2f, length * 0.4f, 0f),  // 3 오른쪽
            new Vector3(0f, length, 0f)                  // 4 잎 끝
        };

        int[] triangles = new int[]
        {
            0, 2, 1,
            0, 3, 2,
            1, 2, 4,
            2, 3, 4,

            // 뒷면
            1, 2, 0,
            2, 3, 0,
            4, 2, 1,
            4, 3, 2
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
