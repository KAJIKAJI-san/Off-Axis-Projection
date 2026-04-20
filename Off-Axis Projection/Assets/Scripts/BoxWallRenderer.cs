using UnityEngine;

/// <summary>
/// 箱の5面（正面以外）をメッシュとして生成し描画する。
/// 正面は開放してOff-Axis Projectionの「窓」として機能させる。
/// Cull Offのカスタムシェーダーを使い、GL.invertCullingの影響を受けない。
/// </summary>
[RequireComponent(typeof(BoxDisplay))]
public class BoxWallRenderer : MonoBehaviour
{
    [Header("マテリアル")]
    public Material wallMaterial;

    [Header("壁の色")]
    public Color backColor = new Color(0.45f, 0.45f, 0.50f);
    public Color bottomColor = new Color(0.35f, 0.35f, 0.38f);
    public Color topColor = new Color(0.50f, 0.50f, 0.55f);
    public Color leftColor = new Color(0.40f, 0.40f, 0.43f);
    public Color rightColor = new Color(0.40f, 0.40f, 0.43f);

    private BoxDisplay boxDisplay;

    private void Start()
    {
        boxDisplay = GetComponent<BoxDisplay>();
        boxDisplay.OnDimensionsChanged += RebuildWalls;
        CreateWalls();
    }

    private void OnDestroy()
    {
        if (boxDisplay != null)
            boxDisplay.OnDimensionsChanged -= RebuildWalls;
    }

    private void RebuildWalls()
    {
        // 既存の壁を削除
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i);
            if (child.name.StartsWith("Wall_"))
                Destroy(child.gameObject);
        }
        CreateWalls();
    }

    private void CreateWalls()
    {
        float halfW = boxDisplay.width / 2f;
        float h = boxDisplay.height;
        float halfD = boxDisplay.depth / 2f;

        // 原点＝底面中央。Y=0が底面、Y=hが上面。
        CreateQuad("Wall_Back", backColor,
            new Vector3(-halfW, 0f, -halfD),
            new Vector3(halfW, 0f, -halfD),
            new Vector3(halfW, h, -halfD),
            new Vector3(-halfW, h, -halfD));

        CreateQuad("Wall_Bottom", bottomColor,
            new Vector3(-halfW, 0f, halfD),
            new Vector3(halfW, 0f, halfD),
            new Vector3(halfW, 0f, -halfD),
            new Vector3(-halfW, 0f, -halfD));

        CreateQuad("Wall_Top", topColor,
            new Vector3(-halfW, h, -halfD),
            new Vector3(halfW, h, -halfD),
            new Vector3(halfW, h, halfD),
            new Vector3(-halfW, h, halfD));

        CreateQuad("Wall_Left", leftColor,
            new Vector3(-halfW, 0f, -halfD),
            new Vector3(-halfW, 0f, halfD),
            new Vector3(-halfW, h, halfD),
            new Vector3(-halfW, h, -halfD));

        CreateQuad("Wall_Right", rightColor,
            new Vector3(halfW, 0f, halfD),
            new Vector3(halfW, 0f, -halfD),
            new Vector3(halfW, h, -halfD),
            new Vector3(halfW, h, halfD));
    }

    private void CreateQuad(string name, Color color, Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);

        var mf = go.AddComponent<MeshFilter>();
        var mr = go.AddComponent<MeshRenderer>();

        var mesh = new Mesh();
        mesh.vertices = new[] { v0, v1, v2, v3 };
        mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
        mesh.RecalculateNormals();

        mf.mesh = mesh;

        // Cull Offのカスタムシェーダーでマテリアルを作成
        var mat = CreateWallMaterial(color);
        mr.material = mat;
    }

    private Material CreateWallMaterial(Color color)
    {
        if (wallMaterial != null)
        {
            var mat = new Material(wallMaterial);
            mat.color = color;
            return mat;
        }

        var shader = Shader.Find("Hidden/BoxWall");
        if (shader == null)
        {
            // フォールバック：Unlit/Color
            shader = Shader.Find("Unlit/Color");
        }
        var m = new Material(shader);
        m.color = color;
        return m;
    }
}
