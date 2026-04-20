using UnityEngine;

/// <summary>
/// メインカメラのrectがフルスクリーンでない場合、その外側（レターボックス部分）を黒で塗りつぶす。
/// 本体カメラより先に実行される背景クリア用の別カメラを自動生成する。
/// </summary>
public class LetterboxClearCamera : MonoBehaviour
{
    [Tooltip("レターボックスの色")]
    public Color letterboxColor = Color.black;

    private Camera bgCam;

    private void Start()
    {
        var mainCam = GetComponent<Camera>();
        if (mainCam == null) mainCam = Camera.main;

        // 背景クリア用カメラを生成
        var go = new GameObject("LetterboxClearCamera");
        go.transform.SetParent(transform, false);
        bgCam = go.AddComponent<Camera>();
        bgCam.clearFlags = CameraClearFlags.SolidColor;
        bgCam.backgroundColor = letterboxColor;
        bgCam.cullingMask = 0; // 何もレンダリングしない（クリアのみ）
        bgCam.depth = (mainCam != null ? mainCam.depth : 0) - 1;
        bgCam.rect = new Rect(0, 0, 1, 1); // フルスクリーン
    }

    private void Update()
    {
        if (bgCam != null)
            bgCam.backgroundColor = letterboxColor;
    }
}
