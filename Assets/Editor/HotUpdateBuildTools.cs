using System.Collections.Generic;
using System.IO;
using System.Linq;
using HybridCLR;
using HybridCLR.Settings;
using UnityEditor;
using UnityEngine;

namespace Endfield.Editor
{
    /// <summary>
    /// 热更 DLL 复制工具。
    ///
    /// HybridCLR 的 CompileDll 输出在 Library/HybridCLR/HotUpdateDlls 下，
    /// Addressables 只能引用 Assets 下的资源，所以这里把编译好的 DLL
    /// 复制到 Assets/HotUpdateRes，并改成 .bytes 后缀。
    ///
    /// 使用顺序：
    /// HybridCLR/CompileDll -> 本菜单 -> 构建 Addressables。
    /// </summary>
    public static class HotUpdateBuildTools
    {
        private const string HotUpdateResRoot = "Assets/HotUpdateRes";

        [MenuItem("Tools/HotUpdate/Copy Hot DLL")]
        public static void CopyHotDll()
        {
            List<string> names = GetHotUpdateAssemblyNames();
            if (names.Count == 0)
            {
                Debug.LogError("[HotUpdate] 没有配置热更程序集，请先检查 HybridCLR/Settings。");
                return;
            }

            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
            string sourceDir = SettingsUtil.GetHotUpdateDllsOutputDirByTarget(target);
            Directory.CreateDirectory(HotUpdateResRoot);

            int copied = 0;
            foreach (string name in names)
            {
                string source = Path.Combine(sourceDir, name + ".dll");
                if (!File.Exists(source))
                {
                    Debug.LogError($"[HotUpdate] 找不到 {source}，请先执行 HybridCLR/CompileDll。");
                    continue;
                }

                string dest = Path.Combine(HotUpdateResRoot, name + ".dll.bytes");
                File.Copy(source, dest, true);
                copied++;
                Debug.Log($"[HotUpdate] 已复制：{source} -> {dest}");
            }

            AssetDatabase.Refresh();
            if (copied == names.Count)
                Debug.Log($"[HotUpdate] 热更 DLL 复制完成，共 {copied} 个。");
        }

        private static List<string> GetHotUpdateAssemblyNames()
        {
            var settings = HybridCLRSettings.instance;
            var names = new List<string>();
            if (settings.hotUpdateAssemblies != null)
            {
                foreach (string name in settings.hotUpdateAssemblies)
                {
                    if (!string.IsNullOrWhiteSpace(name))
                        names.Add(Path.GetFileNameWithoutExtension(name));
                }
            }
            if (settings.hotUpdateAssemblyDefinitions != null)
            {
                foreach (var asmdef in settings.hotUpdateAssemblyDefinitions)
                {
                    if (asmdef != null)
                        names.Add(asmdef.name);
                }
            }
            return names.Distinct().ToList();
        }
    }
}
