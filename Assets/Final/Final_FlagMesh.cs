
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_FlagMesh : MonoBehaviour
{
    [Header("Flag Settings")]
    [SerializeField, Min(0.01f)] private float width = 0.65f;
    [SerializeField, Min(0.01f)] private float height = 1.0f;

    [Range(1, 40)]
    [SerializeField] private int uSegments = 20;

    [Range(1, 40)]
    [SerializeField] private int vSegments = 12;

    [Header("Wave Settings")]
    [SerializeField] private float amplitude = 0.1f;
    [SerializeField] private float frequency = 1.5f;
    [SerializeField] private float speed = 2.0f;
    [SerializeField] private bool animate = true;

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
        if (dirty || mesh == null ||
            (Application.isPlaying && animate))
        {
            float time = Application.isPlaying && animate
                ? Time.time : 0f;

            BuildMesh(time);
            dirty = false;
        }
    }

    private void BuildMesh(float time)
    {
        int uCount = uSegments + 1;
        int vCount = vSegments + 1;

        Vector3[] vertices = new Vector3[uCount * vCount];
        Vector2[] uv = new Vector2[vertices.Length];

        // 깃발의 네 모서리 (로컬 좌표)
        Vector3 corner00 = Vector3.zero;
        Vector3 corner10 = new Vector3(width, 0, 0);
        Vector3 corner01 = new Vector3(0, height, 0);
        Vector3 corner11 = new Vector3(width, height, 0);

        // S23의 Bilinear Patch를 이용한 정점 생성
        for (int j = 0; j < vCount; j++)
        {
            float v = (float)j / vSegments;

            for (int i = 0; i < uCount; i++)
            {
                float u = (float)i / uSegments;
                int index = j * uCount + i;

                Vector3 p =
                    (1 - u) * (1 - v) * corner00 +
                    u * (1 - v) * corner10 +
                    (1 - u) * v * corner01 +
                    u * v * corner11;

                // 기말 추가 구현: 바람에 의한 물결 변형
                float wave = Mathf.Sin(
                    u * frequency * 2f * Mathf.PI
                    + v * 0.8f
                    - time * speed
                );

                // 깃대 쪽은 고정하고 끝부분은 크게 움직임
                p.z += wave * amplitude * u;

                vertices[index] = p;
                uv[index] = new Vector2(u, v);
            }
        }

        // S23 방식으로 사각형마다 삼각형 2개 생성
        int[] triangles =
            new int[uSegments * vSegments * 6];

        int t = 0;

        for (int j = 0; j < vSegments; j++)
        {
            for (int i = 0; i < uSegments; i++)
            {
                int a = j * uCount + i;
                int b = a + 1;
                int c = a + uCount;
                int d = c + 1;

                triangles[t++] = a;
                triangles[t++] = c;
                triangles[t++] = b;

                triangles[t++] = b;
                triangles[t++] = c;
                triangles[t++] = d;
            }
        }

        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "Final_Flag";
            mesh.hideFlags = HideFlags.DontSave;
            mesh.MarkDynamic();
        }

        mesh.Clear();

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;

        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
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
