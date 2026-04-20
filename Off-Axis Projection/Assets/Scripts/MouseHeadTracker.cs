using UnityEngine;

/// <summary>
/// マウス位置を仮想的な視点位置に変換する。
/// 実際のヘッドトラッキング（Webカメラ+顔認識等）の代用として使用。
/// </summary>
public class MouseHeadTracker : MonoBehaviour
{
    [Header("トラッキング設定")]
    [Tooltip("視点が動く範囲（左右）")]
    public float horizontalRange = 0.3f;
    [Tooltip("視点が動く範囲（上下）")]
    public float verticalRange = 0.2f;
    [Tooltip("スクリーンからの基準距離")]
    public float baseDistance = 0.5f;
    [Tooltip("箱の底面からの視点の高さオフセット")]
    public float heightOffset = 0.35f;
    [Tooltip("動きの滑らかさ（大きいほど追従が速い）")]
    public float smoothSpeed = 8f;

    [Header("参照")]
    [Tooltip("箱の中心位置（視点移動の基準点）")]
    public Transform boxCenter;

    private Vector3 targetPosition;

    private void Start()
    {
        if (boxCenter != null)
            targetPosition = GetCenterPosition();
    }

    private Vector3 GetCenterPosition()
    {
        // 箱の底面中央から高さオフセット分上げた位置を基準に、手前にbaseDistance分離れる
        return boxCenter.position + boxCenter.up * heightOffset + boxCenter.forward * baseDistance;
    }

    private void Update()
    {
        if (boxCenter == null) return;

        // マウス位置を-1〜1の範囲に正規化
        float mx = (Input.mousePosition.x / Screen.width - 0.5f) * 2f;
        float my = (Input.mousePosition.y / Screen.height - 0.5f) * 2f;

        // 箱の正面中央からbaseDistance離れた位置を基準に、左右上下に動かす
        Vector3 center = GetCenterPosition();
        targetPosition = center
            + boxCenter.right * (mx * horizontalRange)
            + boxCenter.up * (my * verticalRange);

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothSpeed);
    }
}
