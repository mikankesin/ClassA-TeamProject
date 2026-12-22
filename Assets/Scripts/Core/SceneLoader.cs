using System;
using System.Collections;
using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0067, CS0169, CS0414, CS0649

/// <summary>
/// シーンの切り替えを担当する。フェードアウト → 読み込み → フェードインをまとめて行う。
/// シーンをまたいで1つだけ存在する（GameManager と同じ GameObject に付けてもよい）。
///
/// 使い方:
///   SceneLoader.Instance.LoadScene(SceneNames.Title);
/// </summary>
[DefaultExecutionOrder(-500)] // 他のスクリプトの OnEnable より先に Instance を用意する
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [Tooltip("画面を暗くする / 明るくするもの")]
    [SerializeField] ScreenFader fader;

    [Tooltip("フェードにかける時間（秒）")]
    [SerializeField] float fadeDuration = 0.4f;

    /// <summary>読み込み中か。読み込み中に LoadScene を呼んでも無視する。</summary>
    public bool IsLoading { get; private set; }

    /// <summary>読み込みを始めた（フェードアウト前）。引数はシーン名。</summary>
    public event Action<string> LoadStarted;
    /// <summary>読み込みが終わった（フェードイン前）。引数はシーン名。新しいシーンの初期化に使う。</summary>
    public event Action<string> LoadCompleted;

    void Awake()
    {
        // TODO: すでに Instance があれば自分を Destroy、なければ Instance = this にして DontDestroyOnLoad。
    }

    /// <summary>シーンを読み込む（フェード付き）。</summary>
    public void LoadScene(string sceneName)
    {
        // TODO: IsLoading なら何もしない。そうでなければ StartCoroutine(LoadRoutine(sceneName))。
    }

    /// <summary>今のシーンを読み直す（やり直し用）。</summary>
    public void ReloadCurrentScene()
    {
        // TODO: SceneManager.GetActiveScene().name で LoadScene。
    }

    IEnumerator LoadRoutine(string sceneName)
    {
        // TODO: 1. IsLoading = true、LoadStarted
        //       2. fader.FadeOut(fadeDuration) を待つ
        //       3. SceneManager.LoadSceneAsync(sceneName) が終わるまで待つ
        //       4. LoadCompleted
        //       5. fader.FadeIn(fadeDuration) を待つ、IsLoading = false
        //       ※ ポーズ中（timeScale = 0）でも動くよう、待ち時間は unscaled で数える
        yield break;
    }
}
