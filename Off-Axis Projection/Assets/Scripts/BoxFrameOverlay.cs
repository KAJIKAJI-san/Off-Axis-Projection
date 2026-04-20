using UnityEngine;

/// <summary>
/// 画面端に固定フレーム（箱の正面開口部の枠）を描画する。
/// Off-Axis Projectionでは箱の正面がビューポート端に対応するため、
/// このフレームは常に固定され、箱の中を覗いている錯覚を強化する。
/// </summary>
public class BoxFrameOverlay : MonoBehaviour
{
    [Header("フレーム設定")]
    [Tooltip("フレームの太さ（ピクセル）")]
    public float frameWidth = 30f;
    [Tooltip("フレームの色")]
    public Color frameColor = new Color(0.15f, 0.15f, 0.15f, 1f);
    [Tooltip("フレーム内側のハイライト線の色")]
    public Color edgeHighlightColor = new Color(0.4f, 0.4f, 0.4f, 1f);
    [Tooltip("ハイライト線の太さ")]
    public float edgeHighlightWidth = 2f;

    private Texture2D pixel;

    private void Start()
    {
        pixel = new Texture2D(1, 1);
        pixel.SetPixel(0, 0, Color.white);
        pixel.Apply();
    }

    private void OnGUI()
    {
        if (pixel == null) return;

        float w = Screen.width;
        float h = Screen.height;
        float fw = frameWidth;

        // フレーム色で4辺を描画
        GUI.color = frameColor;

        // 上
        GUI.DrawTexture(new Rect(0, 0, w, fw), pixel);
        // 下
        GUI.DrawTexture(new Rect(0, h - fw, w, fw), pixel);
        // 左
        GUI.DrawTexture(new Rect(0, fw, fw, h - fw * 2), pixel);
        // 右
        GUI.DrawTexture(new Rect(w - fw, fw, fw, h - fw * 2), pixel);

        // フレーム内側にハイライト線
        GUI.color = edgeHighlightColor;
        float ew = edgeHighlightWidth;

        // 上の内側線
        GUI.DrawTexture(new Rect(fw, fw, w - fw * 2, ew), pixel);
        // 下の内側線
        GUI.DrawTexture(new Rect(fw, h - fw - ew, w - fw * 2, ew), pixel);
        // 左の内側線
        GUI.DrawTexture(new Rect(fw, fw, ew, h - fw * 2), pixel);
        // 右の内側線
        GUI.DrawTexture(new Rect(w - fw - ew, fw, ew, h - fw * 2), pixel);

        GUI.color = Color.white;
    }

    private void OnDestroy()
    {
        if (pixel != null)
            Destroy(pixel);
    }
}
