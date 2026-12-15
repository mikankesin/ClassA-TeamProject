/// <summary>
/// シーン名をまとめた定数。シーン名を文字列で直接書かずに、ここを使うこと（打ち間違い防止）。
/// シーンを追加したら、ここに足して File > Build Profiles（Build Settings）のシーン一覧にも登録する。
/// ステージのシーン名は StageData に持たせるので、ここには書かない。
/// </summary>
public static class SceneNames
{
    /// <summary>タイトル画面</summary>
    public const string Title = "Title";
    /// <summary>参加画面（1P・2P がボタンを押して参加する）</summary>
    public const string Lobby = "Lobby";
}
