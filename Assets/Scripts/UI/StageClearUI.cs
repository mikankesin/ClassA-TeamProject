using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

/// <summary>
/// ステージクリア画面。StageManager.StageCleared で表示する。各ステージシーンの Canvas に付ける。
/// </summary>
public class StageClearUI : MonoBehaviour
{
    [Tooltip("画面全体（表示 / 非表示を切り替える）")]
    [SerializeField] GameObject panel;

    [SerializeField] TMP_Text stageNameText;
    [SerializeField] TMP_Text clearTimeText;

    [SerializeField] Button nextButton;
    [SerializeField] Button retryButton;
    [SerializeField] Button titleButton;

    void OnEnable()
    {
        // TODO: StageManager.Current の StageCleared を購読、ボタンの onClick を登録。最初は Hide()。
        //       StageManager.Current がまだ null の場合があるので、Start で購読してもよい。
    }

    void OnDisable()
    {
        // TODO: 購読と onClick の登録を解除。
    }

    void OnStageCleared(StageResult result)
    {
        // TODO: Show(result)。
    }

    public void Show(StageResult result)
    {
        // TODO: ステージ名と FormatTime(result.ClearTime) を表示して panel を出す。
        //       最後のステージなら nextButton を隠す（GameManager の StageDatabase.GetNextStage で判定）。
        //       nextButton（無ければ retryButton）を選択状態にする。
    }

    public void Hide()
    {
        // TODO: panel を非表示。
    }

    /// <summary>秒を「1:23.45」のような文字列にする。</summary>
    static string FormatTime(float seconds)
    {
        // TODO: 分・秒・1/100秒に分けて文字列にする。
        return string.Empty;
    }

    void OnNextClicked()
    {
        // TODO: GameManager.Instance.GoToNextStage()。
    }

    void OnRetryClicked()
    {
        // TODO: GameManager.Instance.RestartStage()。
    }

    void OnTitleClicked()
    {
        // TODO: GameManager.Instance.GoToTitle()。
    }
}
