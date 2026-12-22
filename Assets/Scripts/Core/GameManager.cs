using System;
using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0067, CS0169, CS0414, CS0649

/// <summary>ゲーム全体の状態。</summary>
public enum GameState
{
    /// <summary>タイトル画面</summary>
    Title,
    /// <summary>参加画面（プレイヤーの参加待ち）</summary>
    Lobby,
    /// <summary>ステージをプレイ中</summary>
    Playing,
    /// <summary>ポーズ中</summary>
    Paused,
    /// <summary>ステージクリア（クリア画面を表示中）</summary>
    StageClear,
}

/// <summary>
/// ゲーム全体の進行を管理する。タイトル → 参加画面 → ステージ → クリア → 次のステージ… の流れを持つ。
/// シーンをまたいで1つだけ存在する（最初のシーンに置くか、起動時に自動生成する）。
///
/// やらないこと:
///   ・シーンの読み込みそのもの → SceneLoader
///   ・ステージ内のクリア判定 → StageManager（クリアしたら CompleteStage を呼んでくる）
/// </summary>
[DefaultExecutionOrder(-500)] // 他のスクリプトの OnEnable より先に Instance を用意する
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Tooltip("ステージの一覧")]
    [SerializeField] StageDatabase stageDatabase;

    /// <summary>今の状態。</summary>
    public GameState State { get; private set; } = GameState.Title;

    /// <summary>今プレイしている（最後にプレイした）ステージ。</summary>
    public StageData CurrentStage { get; private set; }

    public StageDatabase StageDatabase => stageDatabase;

    /// <summary>状態が変わった。引数は (前の状態, 新しい状態)。UI の表示切り替えなどに使う。</summary>
    public event Action<GameState, GameState> StateChanged;

    void Awake()
    {
        // TODO: すでに Instance があれば自分を Destroy、なければ Instance = this にして DontDestroyOnLoad。
    }

    void Update()
    {
        // TODO: Playing / Paused のとき、誰かのポーズボタン（PausePressedThisFrame / UI の Cancel）で TogglePause()。
        //       ※ PlayerInputSlot の PausePressed イベントを購読する形でもよい。
    }

    /// <summary>状態を変えて StateChanged を通知する。同じ状態なら何もしない。</summary>
    void ChangeState(GameState newState)
    {
        // TODO: State を更新し、StateChanged?.Invoke(前の状態, newState)。
    }

    // ---------------- 画面遷移 ----------------

    /// <summary>タイトル画面へ戻る。プレイヤーの参加も解除する。</summary>
    public void GoToTitle()
    {
        // TODO: Time.timeScale を 1 に戻す → SceneLoader で SceneNames.Title を読む → ChangeState(Title)。
        //       InputManager のプレイヤーを全員退出させるかどうかは仕様に合わせて決める。
    }

    /// <summary>参加画面へ進む（タイトルの「はじめる」から呼ぶ）。</summary>
    public void GoToLobby()
    {
        // TODO: SceneLoader で SceneNames.Lobby を読む → ChangeState(Lobby)。InputManager.JoiningEnabled = true。
    }

    /// <summary>ステージを始める。</summary>
    public void StartStage(StageData stage)
    {
        // TODO: CurrentStage = stage → InputManager.JoiningEnabled = false →
        //       InputManager.SetModeAll(InputMode.Player)（クリア画面やポーズからは UI モードのまま来るため）→
        //       SceneLoader で stage.SceneName を読む → ChangeState(Playing)。
    }

    /// <summary>最初のステージを始める（参加画面で全員そろったら呼ぶ）。</summary>
    public void StartFirstStage()
    {
        // TODO: stageDatabase.GetStage(0) で StartStage。
    }

    /// <summary>次のステージへ進む。最後のステージならタイトルへ戻る（エンディングができたらそちらへ）。</summary>
    public void GoToNextStage()
    {
        // TODO: stageDatabase.GetNextStage(CurrentStage) があれば StartStage、なければ GoToTitle。
    }

    /// <summary>今のステージを最初からやり直す。</summary>
    public void RestartStage()
    {
        // TODO: Time.timeScale を 1 に戻す → CurrentStage を StartStage し直す。
        //       （シーンを読み直さず StageManager.ResetStage() で済ませる方式にしてもよい）
    }

    /// <summary>ステージクリア（StageManager から呼ばれる）。</summary>
    public void CompleteStage(StageResult result)
    {
        // TODO: ChangeState(StageClear) → 全員の入力を UI モードに（InputManager.SetModeAll）。
        //       クリア記録の保存をするならここで。
    }

    // ---------------- ポーズ ----------------

    /// <summary>ポーズする。Playing のときだけ有効。</summary>
    public void PauseGame()
    {
        // TODO: Time.timeScale = 0 → InputManager.SetModeAll(InputMode.UI) → ChangeState(Paused)。
    }

    /// <summary>ポーズを解除する。</summary>
    public void ResumeGame()
    {
        // TODO: Time.timeScale = 1 → InputManager.SetModeAll(InputMode.Player) → ChangeState(Playing)。
    }

    /// <summary>ポーズ中なら解除、プレイ中ならポーズ。</summary>
    public void TogglePause()
    {
        // TODO: State を見て PauseGame / ResumeGame を呼び分ける。
    }

    /// <summary>ゲームを終了する（タイトルの「おわる」から呼ぶ）。</summary>
    public void QuitGame()
    {
        // TODO: エディタなら UnityEditor.EditorApplication.isPlaying = false、ビルドなら Application.Quit()。
        //       （#if UNITY_EDITOR で分ける）
    }
}
