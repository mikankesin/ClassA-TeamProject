using System;
using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0067, CS0169, CS0414, CS0649

/// <summary>
/// ステージ1つの進行を管理する。各ステージのシーンに1つ置く。
///   ・ステージの開始（プレイヤーを出す・カメラを合わせる・BGM）
///   ・クリア判定（全員がそれぞれの出口に入ったらクリア）
///   ・やり直し（プレイヤーと IResettable を最初の状態に戻す）
/// ギミックの中身は知らない。ギミック側から「クリア」「やり直し」を伝えたいときはこのクラスのメソッドを呼ぶ。
/// </summary>
[DefaultExecutionOrder(-500)] // 他のスクリプトの OnEnable より先に Current を用意する
public class StageManager : MonoBehaviour
{
    public static StageManager Current { get; private set; }

    [Tooltip("このシーンのプレイヤー生成役")]
    [SerializeField] PlayerSpawner playerSpawner;

    [Tooltip("このシーンのカメラ")]
    [SerializeField] TopDownCamera topDownCamera;

    [Tooltip("このステージの出口。全員がどれかに入ったらクリア")]
    [SerializeField] ExitZone[] exitZones;

    [Tooltip("出口に入ってからクリアになるまでの待ち時間（秒）。一瞬触れただけでクリアにならないように")]
    [SerializeField] float clearDelay = 0.5f;

    /// <summary>プレイ中か（開始済みで、まだクリアしていない）。</summary>
    public bool IsPlaying { get; private set; }

    /// <summary>ステージ開始からの経過時間（秒、ポーズ中は進まない）。</summary>
    public float ElapsedTime { get; private set; }

    /// <summary>やり直した回数。</summary>
    public int ResetCount { get; private set; }

    public event Action StageStarted;
    public event Action<StageResult> StageCleared;
    public event Action StageReset;

    float clearTimer;

    void Awake()
    {
        // TODO: Current = this。
    }

    void OnDestroy()
    {
        // TODO: Current が自分なら null に戻す。
    }

    void OnEnable()
    {
        // TODO: exitZones の PlayerEntered / PlayerExited を購読（どちらも CheckClear を呼ぶだけでよい）。
    }

    void OnDisable()
    {
        // TODO: OnEnable で購読したイベントを解除。
    }

    void Start()
    {
        // TODO: BeginStage()。
    }

    void Update()
    {
        // TODO: IsPlaying なら ElapsedTime を加算（Time.deltaTime なのでポーズ中は自然に止まる）。
        //       全員が出口にいる状態が clearDelay 秒続いたら CompleteStage()。
    }

    /// <summary>ステージを開始する。</summary>
    public void BeginStage()
    {
        // TODO: 1. ElapsedTime / ResetCount を 0 に
        //       2. 参加済みのプレイヤーを出す（PlayerSpawner が OnEnable で出していれば不要）
        //       3. topDownCamera.SnapToTargets()
        //       4. GameManager の CurrentStage に BGM があれば AudioManager.PlayBgm
        //       5. IsPlaying = true、StageStarted
    }

    /// <summary>全員がそれぞれ使える出口に入っているか。</summary>
    public bool AreAllPlayersAtExit()
    {
        // TODO: 出ているプレイヤー全員について、Accepts してくれる出口の中にいるかを調べる。
        //       プレイヤーが0人なら false。
        return false;
    }

    void CheckClear()
    {
        // TODO: AreAllPlayersAtExit() でなければ clearTimer を 0 に戻す。
    }

    /// <summary>ステージクリアにする（出口以外の条件でクリアさせたいギミックからも呼べる）。</summary>
    public void CompleteStage()
    {
        // TODO: IsPlaying でなければ何もしない。IsPlaying = false →
        //       プレイヤーの操作を止める（PlayerController.SetCanControl(false)）→
        //       StageResult を作って StageCleared → GameManager.Instance.CompleteStage(result)。
    }

    /// <summary>ステージをやり直す（シーンを読み直さずに、その場で最初の状態に戻す）。</summary>
    public void ResetStage()
    {
        // TODO: 1. ResetCount++、clearTimer = 0、出口の Clear()
        //       2. 全プレイヤーを playerSpawner.RespawnPlayer
        //       3. シーン内の IResettable をすべて ResetState()
        //          （FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None) から IResettable を探す）
        //       4. topDownCamera.SnapToTargets()、StageReset
    }
}
