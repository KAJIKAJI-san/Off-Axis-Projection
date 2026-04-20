using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UniGLTF;
using UniVRM10;

/// <summary>
/// VRM 1.0モデルをランタイムでロードし、箱の中央に配置する。
/// </summary>
public class VrmModelLoader : MonoBehaviour
{
    [Header("VRMファイルパス")]
    [Tooltip("VRMファイルの絶対パスまたはStreamingAssetsからの相対パス")]
    public string vrmFilePath = "";

    [Header("配置設定")]
    [Tooltip("モデルを配置する親Transform（箱の中央）")]
    public Transform modelParent;
    [Tooltip("モデルのスケール")]
    public float modelScale = 1.0f;

    [Header("ファイル選択")]
    [Tooltip("起動時にファイルダイアログを開く")]
    public bool openFileDialogOnStart = false;

    private Vrm10Instance currentModel;

    private async void Start()
    {
        if (!string.IsNullOrEmpty(vrmFilePath))
        {
            await LoadVrm(vrmFilePath);
        }
    }

    /// <summary>
    /// 指定パスからVRMモデルをロードする。
    /// </summary>
    public async Task LoadVrm(string path)
    {
        if (!File.Exists(path))
        {
            Debug.LogError($"VRMファイルが見つかりません: {path}");
            return;
        }

        // 既存モデルを破棄
        if (currentModel != null)
        {
            Destroy(currentModel.gameObject);
            currentModel = null;
        }

        try
        {
            byte[] bytes = File.ReadAllBytes(path);

            var vrm10Instance = await Vrm10.LoadBytesAsync(
                bytes,
                canLoadVrm0X: true,
                materialGenerator: null,
                vrmMetaInformationCallback: null,
                ct: destroyCancellationToken
            );

            if (vrm10Instance == null)
            {
                Debug.LogError("VRMのロードに失敗しました");
                return;
            }

            currentModel = vrm10Instance;
            GameObject modelObj = vrm10Instance.gameObject;

            // 親を設定
            if (modelParent != null)
            {
                modelObj.transform.SetParent(modelParent, false);
            }

            // スケールと位置を調整
            modelObj.transform.localPosition = Vector3.zero;
            modelObj.transform.localRotation = Quaternion.identity;
            modelObj.transform.localScale = Vector3.one * modelScale;

            Debug.Log($"VRMモデルをロードしました: {path}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"VRMロードエラー: {e.Message}\n{e.StackTrace}");
        }
    }

    /// <summary>
    /// 外部からロードパスを指定してロードする（UIボタン等から呼び出し用）。
    /// </summary>
    public void LoadFromPath(string path)
    {
        _ = LoadVrm(path);
    }
}
