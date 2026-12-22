using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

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
        if (StageManager.Current != null)
            StageManager.Current.StageCleared += OnStageCleared;

        if (nextButton != null)
            nextButton.onClick.AddListener(OnNextClicked);

        if (retryButton != null)
            retryButton.onClick.AddListener(OnRetryClicked);

        if (titleButton != null)
            titleButton.onClick.AddListener(OnTitleClicked);

        Hide();
    }

    void OnDisable()
    {
        // TODO: 購読と onClick の登録を解除。
        if (StageManager.Current != null)
            StageManager.Current.StageCleared -= OnStageCleared;

        if (nextButton != null)
            nextButton.onClick.RemoveListener(OnNextClicked);

        if (retryButton != null)
            retryButton.onClick.RemoveListener(OnRetryClicked);

        if (titleButton != null)
            titleButton.onClick.RemoveListener(OnTitleClicked);
    }

    void OnStageCleared(StageResult result)
    {
        // TODO: Show(result)。
        Show(result);
    }

    public void Show(StageResult result)
    {
        // TODO: ステージ名と FormatTime(result.ClearTime) を表示して panel を出す。
        //       最後のステージなら nextButton を隠す（GameManager の StageDatabase.GetNextStage で判定）。
        //       nextButton（無ければ retryButton）を選択状態にする。
        if (panel != null)
            panel.SetActive(true);

        if (stageNameText != null)
        {
            stageNameText.text =
                result.Stage != null
                    ? result.Stage.DisplayName
                    : "STAGE CLEAR";
        }

        if (clearTimeText != null)
            clearTimeText.text = FormatTime(result.ClearTime);

        bool hasNext = false;

        if (GameManager.Instance != null &&
            GameManager.Instance.StageDatabase != null)
        {
            hasNext =
                GameManager.Instance.StageDatabase.GetNextStage(
                    result.Stage
                ) != null;
        }

        if (nextButton != null)
            nextButton.gameObject.SetActive(hasNext);

        Button selectedButton =
            hasNext ? nextButton : retryButton;

        if (EventSystem.current != null &&
            selectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(
                selectedButton.gameObject
            );
        }

        if (AudioManager.Instance != null &&
            AudioManager.Instance.Library != null)
        {
            AudioManager.Instance.PlaySe(
                AudioManager.Instance.Library.JingleStageClear
            );
        }
    }

    public void Hide()
    {
        // TODO: panel を非表示。
        if (panel != null)
            panel.SetActive(false);
    }

    /// <summary>秒を「1:23.45」のような文字列にする。</summary>
    static string FormatTime(float seconds)
    {
        // TODO: 分・秒・1/100秒に分けて文字列にする。
        int totalCentiseconds = Mathf.Max(
            0,
            Mathf.FloorToInt(seconds * 100f)
        );

        int minutes = totalCentiseconds / 6000;

        int remaining = totalCentiseconds % 6000;

        int sec = remaining / 100;

        int centiseconds = remaining % 100;

        return string.Format(
            "{0}:{1:00}.{2:00}",
            minutes,
            sec,
            centiseconds
        );
        //return string.Empty;
    }

    void OnNextClicked()
    {
        // TODO: GameManager.Instance.GoToNextStage()。
        GameManager.Instance?.GoToNextStage();
    }

    void OnRetryClicked()
    {
        // TODO: GameManager.Instance.RestartStage()。
        GameManager.Instance?.RestartStage();
    }

    void OnTitleClicked()
    {
        // TODO: GameManager.Instance.GoToTitle()。
        GameManager.Instance?.GoToTitle();
    }
}
