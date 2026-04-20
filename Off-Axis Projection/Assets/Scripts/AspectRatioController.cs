using UnityEngine;

/// <summary>
/// カメラのビューポートを固定アスペクト比に維持する。
/// ウィンドウサイズが変わってもレターボックス/ピラーボックスで補正する。
/// </summary>
[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(-100)]
public class AspectRatioController : MonoBehaviour
{
    [Tooltip("目標アスペクト比（width / height）。0以下の場合、BoxDisplayから自動取得")]
    public float targetAspect = 0f;

    [Tooltip("0以下のときに参照するBoxDisplay")]
    public BoxDisplay boxDisplay;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        float aspect = targetAspect;
        if (aspect <= 0f)
        {
            if (boxDisplay == null)
                boxDisplay = FindObjectOfType<BoxDisplay>();
            if (boxDisplay != null && boxDisplay.height > 0f)
                aspect = boxDisplay.width / boxDisplay.height;
        }
        if (aspect <= 0f) return;

        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / aspect;

        Rect rect = new Rect(0, 0, 1, 1);
        if (scaleHeight < 1.0f)
        {
            // ウィンドウが目標より横長でない（縦長or一致） → 上下レターボックス
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0f;
            rect.y = (1.0f - scaleHeight) / 2.0f;
        }
        else
        {
            // ウィンドウが目標より横長 → 左右ピラーボックス
            float scaleWidth = 1.0f / scaleHeight;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0f;
        }
        cam.rect = rect;
    }

    private void OnDisable()
    {
        if (cam != null)
            cam.rect = new Rect(0, 0, 1, 1);
    }
}
