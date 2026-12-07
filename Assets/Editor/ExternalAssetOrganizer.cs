using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// アセットストア / .unitypackage をインポートしたとき、
/// Assets 直下に新しく増えたフォルダを Assets/ExternalAssets/ に自動で移動する。
/// ExternalAssets は .gitignore で除外されるので、各メンバーが自分でインポートする。
/// インポートしたパッケージ名は リポジトリ直下の ExternalAssets.md に自動で追記される。
/// </summary>
[InitializeOnLoad]
public static class ExternalAssetOrganizer
{
    public const string TargetFolder = "Assets/ExternalAssets";

    const string SnapshotKey = "ExternalAssetOrganizer.Snapshot";
    const string EnabledKey = "ExternalAssetOrganizer.Enabled";
    const string ListFileName = "ExternalAssets.md";

    // 移動しないフォルダ（Assets 直下にないと動かない特殊フォルダ / チームで共有するもの）
    static readonly HashSet<string> KeepAtRoot = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "ExternalAssets",
        "Editor",
        "Plugins",
        "StreamingAssets",
        "Gizmos",
        "Editor Default Resources",
        "Resources",
        "Scenes",
        "Settings",
        "TextMesh Pro",
    };

    static ExternalAssetOrganizer()
    {
        AssetDatabase.importPackageStarted += OnImportStarted;
        AssetDatabase.importPackageCompleted += OnImportCompleted;
        AssetDatabase.importPackageCancelled += _ => ClearSnapshot();
        AssetDatabase.importPackageFailed += (_, __) => ClearSnapshot();
    }

    static bool Enabled
    {
        get => EditorPrefs.GetBool(EnabledKey, true);
        set => EditorPrefs.SetBool(EnabledKey, value);
    }

    // ---------------- インポート処理 ----------------

    static void OnImportStarted(string packageName)
    {
        // インポート前の Assets 直下を記録（ドメインリロードを跨いでも残るよう SessionState に保存）
        SessionState.SetString(SnapshotKey, string.Join("\n", GetRootEntries()));
    }

    static void OnImportCompleted(string packageName)
    {
        var before = SessionState.GetString(SnapshotKey, null);
        ClearSnapshot();
        if (!Enabled || before == null) return;

        var beforeSet = new HashSet<string>(before.Split('\n'), StringComparer.OrdinalIgnoreCase);
        var added = GetRootEntries()
            .Where(name => !beforeSet.Contains(name) && !KeepAtRoot.Contains(name))
            .ToList();

        if (added.Count > 0)
        {
            EnsureTargetFolder();
            var moved = added.Where(name => MoveToTarget("Assets/" + name)).ToList();
            if (moved.Count > 0)
            {
                Debug.Log($"[ExternalAssetOrganizer] \"{packageName}\" を {TargetFolder} に移動しました: {string.Join(", ", moved)}");
            }
        }
        AppendToList(packageName);
    }

    // ---------------- メニュー ----------------

    const string MoveMenu = "Assets/外部アセットとして ExternalAssets に移動";
    const string ToggleMenu = "Tools/ExternalAssets/インポート時に自動移動する";

    [MenuItem(MoveMenu, false, 2000)]
    static void MoveSelected()
    {
        EnsureTargetFolder();
        foreach (var obj in Selection.objects)
        {
            var path = AssetDatabase.GetAssetPath(obj);
            if (!string.IsNullOrEmpty(path)) MoveToTarget(path);
        }
    }

    [MenuItem(MoveMenu, true)]
    static bool MoveSelectedValidate()
    {
        return Selection.objects.Any(o =>
        {
            var p = AssetDatabase.GetAssetPath(o);
            return !string.IsNullOrEmpty(p) && p.StartsWith("Assets/") && !p.StartsWith(TargetFolder);
        });
    }

    [MenuItem(ToggleMenu)]
    static void ToggleEnabled() => Enabled = !Enabled;

    [MenuItem(ToggleMenu, true)]
    static bool ToggleEnabledValidate()
    {
        Menu.SetChecked(ToggleMenu, Enabled);
        return true;
    }

    // ---------------- ヘルパー ----------------

    static IEnumerable<string> GetRootEntries()
    {
        // フォルダと、Assets 直下に置かれたファイル（.meta 以外）
        var dirs = AssetDatabase.GetSubFolders("Assets").Select(Path.GetFileName);
        var files = Directory.GetFiles(Application.dataPath)
            .Select(Path.GetFileName)
            .Where(f => !f.EndsWith(".meta", StringComparison.OrdinalIgnoreCase));
        return dirs.Concat(files);
    }

    static void EnsureTargetFolder()
    {
        if (!AssetDatabase.IsValidFolder(TargetFolder))
        {
            AssetDatabase.CreateFolder("Assets", "ExternalAssets");
        }
    }

    static bool MoveToTarget(string assetPath)
    {
        var dest = AssetDatabase.GenerateUniqueAssetPath($"{TargetFolder}/{Path.GetFileName(assetPath)}");
        var error = AssetDatabase.MoveAsset(assetPath, dest); // GUID は維持されるので参照は切れない
        if (!string.IsNullOrEmpty(error))
        {
            Debug.LogWarning($"[ExternalAssetOrganizer] {assetPath} を移動できませんでした: {error}");
            return false;
        }
        return true;
    }

    static void AppendToList(string packageName)
    {
        if (string.IsNullOrEmpty(packageName)) return;
        var path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, ListFileName);
        var line = $"- {packageName}";
        var lines = File.Exists(path) ? File.ReadAllLines(path) : Array.Empty<string>();
        if (lines.Any(l => l.Trim() == line)) return;
        File.AppendAllText(path, line + Environment.NewLine);
    }

    static void ClearSnapshot() => SessionState.EraseString(SnapshotKey);
}
