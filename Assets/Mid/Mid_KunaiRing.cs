
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Mid_KunaiRing : MonoBehaviour
{
    [SerializeField] private float ringRadius = 0.07f;
    [SerializeField] private float tubeRadius = 0.018f;
    [SerializeField] private int ringSegments = 24;
    [SerializeField] private int tubeSegments = 8;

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

        int rings = Mathf.Max(3, ringSegments);
        int tubes = Mathf.Max(3, tubeSegments);

        Mesh mesh = new Mesh();
        mesh.name = "Kunai Ring";

        Vector3[] vertices =
            new Vector3[(rings + 1) * (tubes + 1)];

        int[] triangles =
            new int[rings * tubes * 6];

        // 원형 고리 정점 생성
        for (int i = 0; i <= rings; i++)
        {
            float angle = 2f * Mathf.PI * i / rings;

            float cosA = Mathf.Cos(angle);
            float sinA = Mathf.Sin(angle);

            for (int j = 0; j <= tubes; j++)
            {
                float tubeAngle =
                    2f * Mathf.PI * j / tubes;

                float cosB = Mathf.Cos(tubeAngle);
                float sinB = Mathf.Sin(tubeAngle);

                float r = ringRadius + tubeRadius * cosB;

                int index = i * (tubes + 1) + j;

                vertices[index] = new Vector3(
                    r * cosA,
                    r * sinA,
                    tubeRadius * sinB
                );
            }
        }

        // 삼각형 연결
        int triangleIndex = 0;

        for (int i = 0; i < rings; i++)
        {
            for (int j = 0; j < tubes; j++)
            {
                int current = i * (tubes + 1) + j;
                int next = (i + 1) * (tubes + 1) + j;

                triangles[triangleIndex++] = current;
                triangles[triangleIndex++] = current + 1;
                triangles[triangleIndex++] = next;

                triangles[triangleIndex++] = next;
                triangles[triangleIndex++] = current + 1;
                triangles[triangleIndex++] = next + 1;
            }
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
