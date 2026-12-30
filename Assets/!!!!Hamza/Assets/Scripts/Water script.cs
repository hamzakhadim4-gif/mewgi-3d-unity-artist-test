using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class StylizedSeaMesh : MonoBehaviour
{
    [Header("Grid Size")]
    public float width = 260f;
    public float depth = 260f;
    public int xSegments = 64;
    public int zSegments = 64;

    [Header("Stylized Waves")]
    public float waveHeight = 1.1f;
    public float waveSpeed = 1.3f;
    public float waveScale = 0.045f;
    public float secondaryWaveRatio = 0.4f;

    [Header("Scene View Preview")]
    public bool animateInEditMode = true;
    public bool showBoundsInScene = true;

    [Header("Performance")]
    public bool flatShading = true;
    public bool recalculateNormalsEveryFrame = true;

    Mesh mesh;
    Vector3[] baseVertices;
    int[] triangles;

    void OnEnable()
    {
        BuildGridMesh();
        ApplyWaves(GetTime());
    }

    void OnValidate()
    {
        xSegments = Mathf.Max(1, xSegments);
        zSegments = Mathf.Max(1, zSegments);
        width = Mathf.Max(1f, width);
        depth = Mathf.Max(1f, depth);

        if (!isActiveAndEnabled)
            return;

        BuildGridMesh();
        ApplyWaves(GetTime());
    }

    float GetTime()
    {
        if (Application.isPlaying)
            return Time.time * waveSpeed;

#if UNITY_EDITOR
        return animateInEditMode ? (float)EditorApplication.timeSinceStartup * waveSpeed : 0f;
#else
        return 0f;
#endif
    }

    void BuildGridMesh()
    {
        if (mesh == null)
        {
            mesh = new Mesh { name = "StylizedSeaMesh" };
            mesh.hideFlags = HideFlags.DontSave;
        }
        else
        {
            mesh.Clear();
        }

        if (xSegments * zSegments > 65000)
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        int vertCountX = xSegments + 1;
        int vertCountZ = zSegments + 1;
        baseVertices = new Vector3[vertCountX * vertCountZ];
        Vector2[] uvs = new Vector2[baseVertices.Length];

        for (int z = 0; z < vertCountZ; z++)
        {
            for (int x = 0; x < vertCountX; x++)
            {
                int i = z * vertCountX + x;
                float px = (x / (float)xSegments - 0.5f) * width;
                float pz = (z / (float)zSegments - 0.5f) * depth;
                baseVertices[i] = new Vector3(px, 0f, pz);
                uvs[i] = new Vector2(x / (float)xSegments, z / (float)zSegments);
            }
        }

        triangles = new int[xSegments * zSegments * 6];
        int t = 0;
        for (int z = 0; z < zSegments; z++)
        {
            for (int x = 0; x < xSegments; x++)
            {
                int i0 = z * vertCountX + x;
                int i1 = i0 + 1;
                int i2 = i0 + vertCountX;
                int i3 = i2 + 1;

                triangles[t++] = i0;
                triangles[t++] = i2;
                triangles[t++] = i1;

                triangles[t++] = i1;
                triangles[t++] = i2;
                triangles[t++] = i3;
            }
        }

        mesh.vertices = baseVertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;

        if (flatShading)
            ConvertToFlatShaded();
        else
            mesh.RecalculateNormals();

        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void ConvertToFlatShaded()
    {
        Vector3[] oldVerts = mesh.vertices;
        Vector2[] oldUvs = mesh.uv;
        Vector3[] flatVerts = new Vector3[triangles.Length];
        Vector2[] flatUvs = new Vector2[triangles.Length];

        for (int i = 0; i < triangles.Length; i++)
        {
            int idx = triangles[i];
            flatVerts[i] = oldVerts[idx];
            flatUvs[i] = oldUvs[idx];
            triangles[i] = i;
        }

        baseVertices = flatVerts;
        mesh.vertices = flatVerts;
        mesh.uv = flatUvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }

    void Update()
    {
        if (mesh == null || baseVertices == null)
            BuildGridMesh();

        ApplyWaves(GetTime());
    }

    void ApplyWaves(float time)
    {
        if (baseVertices == null || mesh == null)
            return;

        Vector3[] verts = new Vector3[baseVertices.Length];

        for (int i = 0; i < baseVertices.Length; i++)
        {
            Vector3 v = baseVertices[i];
            float n1 = Mathf.PerlinNoise(v.x * waveScale + time * 0.4f, v.z * waveScale + time * 0.35f);
            float n2 = Mathf.PerlinNoise(v.x * waveScale * 2.1f - time * 0.5f, v.z * waveScale * 2.1f + time * 0.25f);
            float h = ((n1 - 0.5f) * 2f + (n2 - 0.5f) * 2f * secondaryWaveRatio) * waveHeight;
            verts[i] = new Vector3(v.x, h, v.z);
        }

        mesh.vertices = verts;
        if (recalculateNormalsEveryFrame)
            mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    void OnDrawGizmos()
    {
        if (!showBoundsInScene)
            return;

        Gizmos.color = new Color(0.1f, 0.8f, 1f, 0.6f);
        Gizmos.DrawWireCube(transform.position, new Vector3(width, waveHeight * 2f, depth));
    }
}