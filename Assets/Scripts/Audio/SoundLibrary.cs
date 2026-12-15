using UnityEngine;

/// <summary>
/// ゲームで使う音をまとめて登録しておく場所。1つだけ作って AudioManager の Library 欄に設定する。
/// 作り方: Project ウィンドウで右クリック → Create → LINKED ROOMS → Sound Library
///         保存場所は Assets/Data/Audio/SoundLibrary.asset
///
/// どの欄にどのファイルを入れるかは docs/サウンド一覧.md を参照。
/// ステージの BGM はここではなく、各ステージの StageData に設定する。
///
/// 使い方（コード側）:
///   var sounds = AudioManager.Instance.Library;
///   AudioManager.Instance.PlaySe(sounds.UiSubmit);
///   AudioManager.Instance.PlayBgm(sounds.BgmTitle);
/// 欄が空（null）のまま鳴らしても、AudioManager 側で何もしないので安全。
/// </summary>
[CreateAssetMenu(menuName = "LINKED ROOMS/Sound Library", fileName = "SoundLibrary")]
public class SoundLibrary : ScriptableObject
{
    // ---------------- BGM ----------------

    [Header("BGM")]
    [Tooltip("B-01  BGM_Title  タイトル画面")]
    [SerializeField] AudioClip bgmTitle = null;

    [Tooltip("B-02  BGM_Lobby  参加画面（空ならタイトルと同じ曲を使う）")]
    [SerializeField] AudioClip bgmLobby = null;

    [Tooltip("B-04  BGM_Ending  エンディング・クレジット（任意）")]
    [SerializeField] AudioClip bgmEnding = null;

    [Header("ジングル（ループしない短い曲）")]
    [Tooltip("J-01  JNG_StageClear  ステージクリア")]
    [SerializeField] AudioClip jingleStageClear = null;

    // ---------------- UI の効果音 ----------------

    [Header("UI の効果音")]
    [Tooltip("U-01  SE_UI_Cursor  カーソル移動")]
    [SerializeField] AudioClip uiCursor = null;

    [Tooltip("U-02  SE_UI_Submit  決定")]
    [SerializeField] AudioClip uiSubmit = null;

    [Tooltip("U-03  SE_UI_Cancel  キャンセル・戻る")]
    [SerializeField] AudioClip uiCancel = null;

    [Tooltip("U-04  SE_UI_Join1P  1P が参加した")]
    [SerializeField] AudioClip uiJoin1P = null;

    [Tooltip("U-05  SE_UI_Join2P  2P が参加した")]
    [SerializeField] AudioClip uiJoin2P = null;

    [Tooltip("U-06  SE_UI_Pause  ポーズを開いた")]
    [SerializeField] AudioClip uiPause = null;

    [Tooltip("U-07  SE_UI_Error  押せないボタンを押した（任意）")]
    [SerializeField] AudioClip uiError = null;

    // ---------------- ゲーム中の効果音 ----------------

    [Header("ゲーム中の効果音")]
    [Tooltip("G-01  SE_Game_Footstep_01〜03  足音（3つ入れると毎回ランダムに鳴らす）")]
    [SerializeField] AudioClip[] footsteps = new AudioClip[0];

    [Tooltip("G-02  SE_Game_ExitEnter  出口に入った")]
    [SerializeField] AudioClip exitEnter = null;

    [Tooltip("G-03  SE_Game_StageReset  ステージをやり直した")]
    [SerializeField] AudioClip stageReset = null;

    [Tooltip("G-04  SE_Game_DeviceLost  コントローラーが切断された")]
    [SerializeField] AudioClip deviceLost = null;

    // ---------------- 読み取り用 ----------------

    public AudioClip BgmTitle => bgmTitle;
    /// <summary>参加画面の BGM。未設定ならタイトルと同じ曲。</summary>
    public AudioClip BgmLobby => bgmLobby != null ? bgmLobby : bgmTitle;
    public AudioClip BgmEnding => bgmEnding;
    public AudioClip JingleStageClear => jingleStageClear;

    public AudioClip UiCursor => uiCursor;
    public AudioClip UiSubmit => uiSubmit;
    public AudioClip UiCancel => uiCancel;
    public AudioClip UiPause => uiPause;
    public AudioClip UiError => uiError;

    public AudioClip ExitEnter => exitEnter;
    public AudioClip StageReset => stageReset;
    public AudioClip DeviceLost => deviceLost;

    /// <summary>参加音。playerIndex 0 = 1P、1 = 2P。3P 以降は 2P と同じ音。</summary>
    public AudioClip GetJoinSe(int playerIndex) => playerIndex == 0 ? uiJoin1P : uiJoin2P;

    /// <summary>足音をランダムに1つ返す。1つも登録されていなければ null。</summary>
    public AudioClip GetRandomFootstep()
    {
        if (footsteps == null || footsteps.Length == 0) return null;
        return footsteps[Random.Range(0, footsteps.Length)];
    }
}
