using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using HybridCLR;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Endfield.Bootstrap
{
    /// <summary>
    /// 热更启动器：从 StreamingAssets 加载热更程序集和 AOT 元数据，
    /// 加载完成后再进入游戏场景。
    ///
    /// 该脚本必须位于 AOT 程序集。它负责加载被排除出主包的热更程序集，
    /// 因此不能依赖热更程序集本身，否则启动时没有代码可以加载它。
    /// </summary>
    public class HotUpdateLauncher : MonoBehaviour
    {
        private const string GameSceneKey = "Assets/Scenes/GameLauncher.unity";
        private const string HybridUpdateDir = "HybridUpdate";
        private const string ManifestFileName = "hotupdate_manifest.json";

        private string _status = "准备加载热更...";
        private AsyncOperationHandle<SceneInstance> _sceneHandle;
        private bool _failed;

        private void Start()
        {
#if UNITY_EDITOR
            // TODO: Editor 下不加载热更 DLL；后续增加开关，模拟完整的加载流程。
            // Editor 下也通过 Addressables 加载场景，保证和 Player 使用同一条加载路径。
            LoadGameScene().Forget();
#else
            LoadAndEnterGame().Forget();
#endif
        }

        /// <summary>
        /// 加载流程：
        /// 1. 读取 manifest，确定要加载的热更程序集和 AOT 元数据；
        /// 2. 先补充 AOT 元数据，保证热更代码可以使用 AOT 泛型；
        /// 3. 再加载热更程序集；
        /// 4. 最后加载游戏场景。
        /// </summary>
        private async UniTaskVoid LoadAndEnterGame()
        {
            try
            {
                // TODO: 当前只做本地文件加载；后续接入 Addressables 的 catalog 检查、下载和失败重试。
                string root = Path.Combine(Application.streamingAssetsPath, HybridUpdateDir);
                string manifestPath = Path.Combine(root, ManifestFileName);
                if (!File.Exists(manifestPath))
                {
                    Fail($"找不到 manifest：{manifestPath}");
                    return;
                }

                _status = "读取 manifest...";
                var manifest = JsonUtility.FromJson<HotUpdateManifest>(File.ReadAllText(manifestPath));
                if (manifest == null || manifest.hotUpdateAssemblies == null || manifest.hotUpdateAssemblies.Length == 0)
                {
                    Fail("manifest 无效或没有热更程序集");
                    return;
                }

                // 1. 补充 AOT 元数据。
                //    热更代码使用 AOT 程序集中的泛型实例化时，缺少元数据会抛出
                //    MissingMethodException 或 "AOT generic method isn't instantiated"。
                if (manifest.aotMetadataAssemblies != null)
                {
                    foreach (string assemblyName in manifest.aotMetadataAssemblies)
                    {
                        string dllPath = Path.Combine(root, "AOT", assemblyName + ".dll.bytes");
                        if (!File.Exists(dllPath))
                        {
                            Fail($"找不到 AOT 元数据：{dllPath}");
                            return;
                        }

                        _status = $"加载 AOT 元数据：{assemblyName}";
                        byte[] dllBytes = File.ReadAllBytes(dllPath);
                        LoadImageErrorCode error = RuntimeApi.LoadMetadataForAOTAssembly(
                            dllBytes, HomologousImageMode.SuperSet);
                        if (error != LoadImageErrorCode.OK)
                        {
                            Fail($"AOT 元数据加载失败：{assemblyName}，{error}");
                            return;
                        }
                    }
                }

                // 2. 加载热更程序集。
                //    AOT 元数据已在上一步补充，这里再加载业务 DLL。
                foreach (string assemblyName in manifest.hotUpdateAssemblies)
                {
                    string dllPath = Path.Combine(root, assemblyName + ".dll.bytes");
                    if (!File.Exists(dllPath))
                    {
                        Fail($"找不到热更 DLL：{dllPath}");
                        return;
                    }

                    _status = $"加载热更程序集：{assemblyName}";
                    byte[] dllBytes = File.ReadAllBytes(dllPath);
                    Assembly.Load(dllBytes);
                    // Assembly.Load 会复制一份字节，不需要在外部保留 dllBytes。
                }

                _status = "进入游戏...";
                await UniTask.NextFrame();
                await LoadGameScene();
            }
            catch (Exception e)
            {
                Fail(e.ToString());
            }
        }

        private async UniTask LoadGameScene()
        {
            _status = "初始化 Addressables...";
            await Addressables.InitializeAsync().Task;

            _status = "加载游戏场景...";
            DontDestroyOnLoad(gameObject);
            _sceneHandle = Addressables.LoadSceneAsync(GameSceneKey, LoadSceneMode.Single);
            await _sceneHandle.Task;

            Debug.Log("[HotUpdateLauncher] 游戏场景加载完成");
        }


        /// <summary>
        /// 加载失败时停留在启动场景，并显示错误信息。
        /// </summary>
        private void Fail(string message)
        {
            _failed = true;
            _status = message;
            Debug.LogError($"[HotUpdateLauncher] {message}");
        }

        // TODO: OnGUI 仅用于临时显示进度；后续替换为正式更新界面。
        /// <summary>
        /// 加载过程中显示当前进度；失败时显示错误信息。
        /// </summary>
        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(20, 20, Screen.width - 40, Screen.height - 40));
            GUILayout.Label(_failed ? "热更加载失败" : "热更加载中");
            GUILayout.Label(_status);
            GUILayout.EndArea();
        }
    }

    /// <summary>
    /// hotupdate_manifest.json 的运行时结构。
    /// 程序集名不带 .dll 后缀，加载时由启动器拼接 ".dll.bytes"。
    /// </summary>
    [Serializable]
    public class HotUpdateManifest
    {
        public string[] hotUpdateAssemblies;
        public string[] aotMetadataAssemblies;
    }
}
