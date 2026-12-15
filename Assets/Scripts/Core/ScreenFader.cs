using System.Collections;
using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

/// <summary>
/// 画面全体を黒く塗ってフェードする。SceneLoader から使う。
/// 一番手前に表示される Canvas（Sort Order を大きく）に、全画面の黒い Image と CanvasGroup を置いて付ける。
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class ScreenFader : MonoBehaviour
{
    CanvasGroup canvasGroup;

    /// <summary>今どれくらい暗いか（0 = 見える、1 = 真っ暗）。</summary>
    public float Alpha => canvasGroup != null ? canvasGroup.alpha : 0f;

    void Awake()
    {
        // TODO: canvasGroup を GetComponent。最初は SetAlpha(0)。
    }

    /// <summary>暗くする。yield return で終わるまで待てる。</summary>
    public IEnumerator FadeOut(float duration)
    {
        // TODO: Fade(1, duration)。暗い間は後ろのボタンを押せないよう blocksRaycasts = true。
        yield break;
    }

    /// <summary>明るくする。yield return で終わるまで待てる。</summary>
    public IEnumerator FadeIn(float duration)
    {
        // TODO: Fade(0, duration)。終わったら blocksRaycasts = false。
        yield break;
    }

    /// <summary>今の濃さから目標の濃さまで、duration 秒かけて変える。</summary>
    IEnumerator Fade(float targetAlpha, float duration)
    {
        // TODO: Time.unscaledDeltaTime で進める（ポーズ中でも動くように）。duration が 0 なら即座に。
        yield break;
    }

    /// <summary>濃さを即座に変える。</summary>
    public void SetAlpha(float alpha)
    {
        // TODO: canvasGroup.alpha = alpha。
    }
}
