using System;
using System.Reflection;
using Cysharp.Threading.Tasks;
using HybridCLR;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Endfield.Bootstrap
{
    /// <summary>
    /// 热更启动器：从 Addressables 加载热更程序集和 AOT 元数据，
    /// 加载完成后再进入游戏场景。
    ///
    /// 该脚本必须位于 AOT 程序集。它负责加载被排除出主包的热更程序集，
    /// 因此不能依赖热更程序集本身，否则启动时没有代码可以加载它。
    /// </summary>
    public class HotUpdateLauncher : MonoBehaviour
    {
        private const string GameSceneKey = "Assets/Scenes/GameLauncher.unity";
        private const string HotUpdateResRoot = "Assets/HotUpdateRes";
        private const string ManifestKey = "Assets/HotUpdateRes/hotupdate_manifest.json";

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
        /// 1. 初始化 Addressables，读取 manifest；
        /// 2. 补充 AOT 元数据，保证热更代码可以使用 AOT 泛型；
        /// 3. 加载热更程序集；
        /// 4. 最后加载游戏场景。
        /// </summary>
        private async UniTaskVoid LoadAndEnterGame()
        {
            try
            {
                // TODO: 增加下载大小提示和失败重试。
                _status = "初始化 Addressables...";
                await Addressables.InitializeAsync().Task;

                // 检查远程 catalog 是否有新版本。
                _status = "检查 catalog 更新...";
                var catalogs = await Addressables.CheckForCatalogUpdates(false).Task;
                if (catalogs != null && catalogs.Count > 0)
                {
                    _status = $"更新 catalog（{catalogs.Count} 个）...";
                    await Addressables.UpdateCatalogs(catalogs, false).Task;
                }

                _status = "读取 manifest...";
                var manifestHandle = Addressables.LoadAssetAsync<TextAsset>(ManifestKey);
                TextAsset manifestAsset = await manifestHandle.Task;
                if (manifestAsset == null)
                {
                    Fail($"找不到 manifest：{ManifestKey}");
                    Addressables.Release(manifestHandle);
                    return;
                }

                var manifest = JsonUtility.FromJson<HotUpdateManifest>(manifestAsset.text);
                Addressables.Release(manifestHandle);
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
                        string key = $"{HotUpdateResRoot}/AOT/{assemblyName}.dll.bytes";
                        var aotHandle = Addressables.LoadAssetAsync<TextAsset>(key);
                        TextAsset aotAsset = await aotHandle.Task;
                        if (aotAsset == null)
                        {
                            Fail($"找不到 AOT 元数据：{key}");
                            Addressables.Release(aotHandle);
                            return;
                        }

                        _status = $"加载 AOT 元数据：{assemblyName}";
                        LoadImageErrorCode error = RuntimeApi.LoadMetadataForAOTAssembly(
                            aotAsset.bytes, HomologousImageMode.SuperSet);
                        Addressables.Release(aotHandle);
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
                    string key = $"{HotUpdateResRoot}/{assemblyName}.dll.bytes";
                    var dllHandle = Addressables.LoadAssetAsync<TextAsset>(key);
                    TextAsset dllAsset = await dllHandle.Task;
                    if (dllAsset == null)
                    {
                        Fail($"找不到热更 DLL：{key}");
                        Addressables.Release(dllHandle);
                        return;
                    }

                    _status = $"加载热更程序集：{assemblyName}";
                    Assembly.Load(dllAsset.bytes);
                    Addressables.Release(dllHandle);
                }

                // 3. 热更程序集加载完成后重载 catalog。
                //    Addressables 初始化时热更类型还不存在，会被缓存成 System.Object；
                //    重载后 OperatorSO 等热更类型才能被正确解析。
                _status = "重载 Addressables catalog...";
                await Addressables.LoadContentCatalogAsync($"{Addressables.RuntimePath}/catalog.json").Task;

                _status = "进入游戏...";
                await UniTask.NextFrame();
                await LoadGameScene();
            }
            catch (Exception e)
            {
                Fail(e.ToString());
            }
        }

        /// <summary>
        /// 初始化 Addressables 并加载游戏场景。
        /// GameLauncher 必须标记为 Addressable，否则这里会加载失败。
        /// </summary>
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
