using UnityEngine;

/// <summary>
/// シーンの初期セットアップを行うヘルパー。
/// 箱、カメラ、トラッキングの接続を自動で行う。
/// </summary>
public class SceneSetup : MonoBehaviour
{
    [Header("参照（自動検索も可）")]
    public BoxDisplay boxDisplay;
    public OffAxisProjection offAxisProjection;
    public MouseHeadTracker headTracker;

    private void Start()
    {
        // コンポーネントを自動検索
        if (boxDisplay == null) boxDisplay = FindObjectOfType<BoxDisplay>();
        if (offAxisProjection == null) offAxisProjection = FindObjectOfType<OffAxisProjection>();
        if (headTracker == null) headTracker = FindObjectOfType<MouseHeadTracker>();

        if (boxDisplay == null || offAxisProjection == null || headTracker == null)
        {
            Debug.LogError("SceneSetup: 必要なコンポーネントが見つかりません");
            return;
        }

        // Off-Axis Projectionのスクリーン基準点を接続
        offAxisProjection.screenBottomLeft = boxDisplay.screenBottomLeft;
        offAxisProjection.screenTopLeft = boxDisplay.screenTopLeft;
        offAxisProjection.screenBottomRight = boxDisplay.screenBottomRight;

        // 視点位置をヘッドトラッカーに接続
        offAxisProjection.eyePosition = headTracker.transform;

        // ヘッドトラッカーの基準を箱に接続
        headTracker.boxCenter = boxDisplay.transform;

        // フレームオーバーレイがなければ追加
        if (FindObjectOfType<BoxFrameOverlay>() == null)
        {
            gameObject.AddComponent<BoxFrameOverlay>();
        }

        // アスペクト比はBoxDisplay.autoAspectでウィンドウに追従するため、
        // AspectRatioControllerやLetterboxClearCameraは不要。もし残っていれば無効化。
        var camGO = offAxisProjection.gameObject;
        var arc = camGO.GetComponent<AspectRatioController>();
        if (arc != null) arc.enabled = false;

        Debug.Log("SceneSetup: Off-Axis Projection セットアップ完了");
    }
}
