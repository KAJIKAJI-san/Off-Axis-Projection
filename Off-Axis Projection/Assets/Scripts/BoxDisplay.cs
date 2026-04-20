using UnityEngine;

/// <summary>
/// 箱（ディスプレイケース）を生成し、Off-Axis Projectionのスクリーン基準点を提供する。
/// 正面は開放されており、残り5面が半透明の壁として描画される。
/// autoAspectが有効なときは、ウィンドウのアスペクト比に合わせてwidthを自動計算する。
/// </summary>
public class BoxDisplay : MonoBehaviour
{
    [Header("箱のサイズ")]
    [Tooltip("trueの場合、ウィンドウのアスペクト比に合わせてwidthを自動計算")]
    public bool autoAspect = true;
    public float width = 1.6f;
    public float height = 0.9f;
    public float depth = 0.2f;

    [Header("スクリーン基準点（自動生成）")]
    [HideInInspector] public Transform screenBottomLeft;
    [HideInInspector] public Transform screenTopLeft;
    [HideInInspector] public Transform screenBottomRight;

    [Header("外観")]
    public Color wallColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);
    public Color edgeColor = new Color(0.8f, 0.8f, 0.8f, 1.0f);

    /// <summary>箱の寸法が変化したときに呼ばれる</summary>
    public event System.Action OnDimensionsChanged;

    private float lastWidth, lastHeight, lastDepth;

    private void Awake()
    {
        UpdateWidthFromAspect();
        CreateScreenAnchors();
        lastWidth = width;
        lastHeight = height;
        lastDepth = depth;
    }

    private void Update()
    {
        UpdateWidthFromAspect();

        if (!Mathf.Approximately(lastWidth, width) ||
            !Mathf.Approximately(lastHeight, height) ||
            !Mathf.Approximately(lastDepth, depth))
        {
            UpdateScreenAnchorPositions();
            lastWidth = width;
            lastHeight = height;
            lastDepth = depth;
            OnDimensionsChanged?.Invoke();
        }
    }

    private void UpdateWidthFromAspect()
    {
        if (autoAspect && Screen.height > 0)
        {
            float aspect = (float)Screen.width / Screen.height;
            width = height * aspect;
        }
    }

    private void CreateScreenAnchors()
    {
        float halfW = width / 2f;
        float halfD = depth / 2f;

        screenBottomLeft = CreateAnchor("ScreenBottomLeft",
            new Vector3(-halfW, 0f, halfD));
        screenTopLeft = CreateAnchor("ScreenTopLeft",
            new Vector3(-halfW, height, halfD));
        screenBottomRight = CreateAnchor("ScreenBottomRight",
            new Vector3(halfW, 0f, halfD));
    }

    private void UpdateScreenAnchorPositions()
    {
        if (screenBottomLeft == null || screenTopLeft == null || screenBottomRight == null)
            return;

        float halfW = width / 2f;
        float halfD = depth / 2f;

        screenBottomLeft.localPosition = new Vector3(-halfW, 0f, halfD);
        screenTopLeft.localPosition = new Vector3(-halfW, height, halfD);
        screenBottomRight.localPosition = new Vector3(halfW, 0f, halfD);
    }

    private Transform CreateAnchor(string name, Vector3 localPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = localPos;
        return go.transform;
    }

    private void OnDrawGizmos()
    {
        float halfW = width / 2f;
        float halfD = depth / 2f;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = edgeColor;

        Vector3 rb0 = new Vector3(-halfW, 0f, -halfD);
        Vector3 rb1 = new Vector3(halfW, 0f, -halfD);
        Vector3 rb2 = new Vector3(halfW, height, -halfD);
        Vector3 rb3 = new Vector3(-halfW, height, -halfD);

        Gizmos.DrawLine(rb0, rb1);
        Gizmos.DrawLine(rb1, rb2);
        Gizmos.DrawLine(rb2, rb3);
        Gizmos.DrawLine(rb3, rb0);

        Vector3 rf0 = new Vector3(-halfW, 0f, halfD);
        Vector3 rf1 = new Vector3(halfW, 0f, halfD);
        Vector3 rf2 = new Vector3(halfW, height, halfD);
        Vector3 rf3 = new Vector3(-halfW, height, halfD);

        Gizmos.DrawLine(rf0, rf1);
        Gizmos.DrawLine(rf1, rf2);
        Gizmos.DrawLine(rf2, rf3);
        Gizmos.DrawLine(rf3, rf0);

        Gizmos.DrawLine(rb0, rf0);
        Gizmos.DrawLine(rb1, rf1);
        Gizmos.DrawLine(rb2, rf2);
        Gizmos.DrawLine(rb3, rf3);
    }
}
