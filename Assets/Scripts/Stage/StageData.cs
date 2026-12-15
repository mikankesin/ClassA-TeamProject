using UnityEngine;

/// <summary>
/// ステージ1つ分の情報。Project ウィンドウで右クリック → Create → LINKED ROOMS → Stage Data で作る。
/// 1ステージ = 1シーン。シーン自体には部屋・ギミック・スポーン地点・出口を置く。
/// </summary>
[CreateAssetMenu(menuName = "LINKED ROOMS/Stage Data", fileName = "Stage_")]
public class StageData : ScriptableObject
{
    [Tooltip("ステージを区別する ID（保存データ等で使う。あとから変えないこと）")]
    [SerializeField] string stageId = "stage_01";

    [Tooltip("画面に出すステージ名")]
    [SerializeField] string displayName = "ステージ 1";

    [Tooltip("このステージのシーン名（Build Profiles に登録しておくこと）")]
    [SerializeField] string sceneName = "Stage_01";

    [Tooltip("ステージ開始時に流す BGM（なしでも可）")]
    [SerializeField] AudioClip bgm;

    public string StageId => stageId;
    public string DisplayName => displayName;
    public string SceneName => sceneName;
    public AudioClip Bgm => bgm;
}
