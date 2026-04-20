using UnityEngine;

/// <summary>
/// カメラにOff-Axis Projectionを適用する（Kooima方式）。
/// worldToCameraMatrixとprojectionMatrixを直接設定し、
/// スクリーン平面（箱の正面開口部）が常にビューポート端に固定されるようにする。
///
/// Kooima方式のビュー行列はdet(回転)=+1だが、Unityの標準ビュー行列はdet=-1のため、
/// GL.invertCullingでカリングを反転して補正する。
/// </summary>
[RequireComponent(typeof(Camera))]
public class OffAxisProjection : MonoBehaviour
{
    [Header("スクリーン四隅（箱の正面パネルに相当）")]
    [Tooltip("スクリーン左下のワールド座標")]
    public Transform screenBottomLeft;
    [Tooltip("スクリーン左上のワールド座標")]
    public Transform screenTopLeft;
    [Tooltip("スクリーン右下のワールド座標")]
    public Transform screenBottomRight;

    [Header("視点")]
    [Tooltip("視点位置（ヘッドトラッキングまたはマウス代用）")]
    public Transform eyePosition;

    [Header("クリッピング")]
    public float nearClip = 0.01f;
    public float farClip = 100f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        // スカイボックスはGL.invertCullingで正しく描画できないため、ソリッドカラーにする
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
    }

    private void LateUpdate()
    {
        if (screenBottomLeft == null || screenTopLeft == null || screenBottomRight == null || eyePosition == null)
            return;

        Vector3 pa = screenBottomLeft.position;   // スクリーン左下
        Vector3 pb = screenBottomRight.position;   // スクリーン右下
        Vector3 pc = screenTopLeft.position;       // スクリーン左上
        Vector3 pe = eyePosition.position;         // 視点

        // スクリーンの座標系を構築
        Vector3 vr = (pb - pa).normalized; // 右方向
        Vector3 vu = (pc - pa).normalized; // 上方向
        Vector3 vn = Vector3.Cross(vr, vu).normalized; // 法線（手前方向）

        // 視点から各コーナーへのベクトル
        Vector3 va = pa - pe;
        Vector3 vb = pb - pe;
        Vector3 vc = pc - pe;

        // 視点からスクリーンまでの距離
        float d = -Vector3.Dot(va, vn);
        if (d <= 0f) d = 0.001f;

        float n = Mathf.Max(nearClip, 0.001f);
        float f = farClip;

        // Near平面でのフラスタム範囲（Kooima方式）
        float l = Vector3.Dot(vr, va) * n / d;
        float r = Vector3.Dot(vr, vb) * n / d;
        float b = Vector3.Dot(vu, va) * n / d;
        float t = Vector3.Dot(vu, vc) * n / d;

        // カメラのtransformを設定（_WorldSpaceCameraPos等のシェーダーユニフォーム用）
        cam.transform.position = pe;

        // ビュー行列を直接構築（Kooima方式）
        Matrix4x4 Rm = Matrix4x4.identity;
        Rm[0, 0] = vr.x; Rm[0, 1] = vr.y; Rm[0, 2] = vr.z;
        Rm[1, 0] = vu.x; Rm[1, 1] = vu.y; Rm[1, 2] = vu.z;
        Rm[2, 0] = vn.x; Rm[2, 1] = vn.y; Rm[2, 2] = vn.z;

        Matrix4x4 Tm = Matrix4x4.identity;
        Tm[0, 3] = -pe.x;
        Tm[1, 3] = -pe.y;
        Tm[2, 3] = -pe.z;

        cam.worldToCameraMatrix = Rm * Tm;
        cam.projectionMatrix = Matrix4x4.Frustum(l, r, b, t, n, f);
    }

    /// <summary>
    /// Kooima方式のビュー行列はdet(回転部)=+1だが、Unityの標準は-1。
    /// この差異によりカリング（表裏判定）が反転するため、描画前にGL.invertCullingで補正する。
    /// </summary>
    private void OnPreRender()
    {
        GL.invertCulling = true;
    }

    private void OnPostRender()
    {
        GL.invertCulling = false;
    }

    private void OnDisable()
    {
        GL.invertCulling = false;
        if (cam != null)
        {
            cam.ResetProjectionMatrix();
            cam.ResetWorldToCameraMatrix();
        }
    }
}
