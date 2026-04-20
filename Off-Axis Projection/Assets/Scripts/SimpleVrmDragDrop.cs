using UnityEngine;

/// <summary>
/// ドラッグ＆ドロップでVRMファイルをロードするためのUI。
/// Windowsのファイルドロップイベントを処理する。
/// </summary>
public class SimpleVrmDragDrop : MonoBehaviour
{
    [Header("参照")]
    public VrmModelLoader modelLoader;

    private void OnGUI()
    {
        if (modelLoader == null)
        {
            modelLoader = FindObjectOfType<VrmModelLoader>();
            if (modelLoader == null) return;
        }

        // 画面上部にガイドテキストを表示
        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = 14,
            alignment = TextAnchor.UpperCenter,
            normal = { textColor = Color.white }
        };

        GUI.Label(new Rect(0, 10, Screen.width, 30),
            "VRMファイルパスを下の入力欄に入力してLoadを押してください", style);

        // 簡易入力欄
        GUI.Label(new Rect(10, 50, 80, 25), "VRM Path:");
        modelLoader.vrmFilePath = GUI.TextField(
            new Rect(90, 50, Screen.width - 200, 25),
            modelLoader.vrmFilePath);

        if (GUI.Button(new Rect(Screen.width - 100, 50, 90, 25), "Load"))
        {
            if (!string.IsNullOrEmpty(modelLoader.vrmFilePath))
            {
                modelLoader.LoadFromPath(modelLoader.vrmFilePath);
            }
        }
    }
}
