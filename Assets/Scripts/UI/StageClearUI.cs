using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ステージクリア画面。StageManager.StageCleared で表示する。各ステージシーンの Canvas に付ける。
/// </summary>
public class StageClearUI : MonoBehaviour
{
    [Tooltip("画面全体（表示 / 非表示を切り替える）。このスクリプトを付けたオブジェクト自身は入れないこと")]
    [SerializeField] GameObject panel;

    [SerializeField] TMP_Text stageNameText;
    [SerializeField] TMP_Text clearTimeText;

    [SerializeField] Button nextButton;
    [SerializeField] Button retryButton;
    [SerializeField] Button titleButton;

    void OnEnable()
    {
        nextButton.onClick.AddListener(OnNextClicked);
        retryButton.onClick.AddListener(OnRetryClicked);
        titleButton.onClick.AddListener(OnTitleClicked);
        if (StageManager.Current != null) StageManager.Current.StageCleared += Show;
        Hide();
    }

    void OnDisable()
    {
        nextButton.onClick.RemoveListener(OnNextClicked);
        retryButton.onClick.RemoveListener(OnRetryClicked);
        titleButton.onClick.RemoveListener(OnTitleClicked);
        if (StageManager.Current != null) StageManager.Current.StageCleared -= Show;
    }

    public void Show(StageResult result)
    {
        // ステージのシーンを直接再生したときは Stage が null になる
        stageNameText.text = result.Stage != null ? result.Stage.DisplayName : "STAGE CLEAR";
        clearTimeText.text = FormatTime(result.ClearTime);

        // 最後のステージでは「次へ」を出さない
        bool hasNext = HasNextStage(result.Stage);
        nextButton.gameObject.SetActive(hasNext);

        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject((hasNext ? nextButton : retryButton).gameObject);

        if (AudioManager.Instance != null) AudioManager.Instance.StopBgm();
        AudioManager.TryPlaySe(s => s.JingleStageClear);
    }

    public void Hide() => panel.SetActive(false);

    static bool HasNextStage(StageData stage)
    {
        var game = GameManager.Instance;
        return stage != null && game != null && game.StageDatabase != null
            && game.StageDatabase.GetNextStage(stage) != null;
    }

    /// <summary>秒を「1:23.45」のような文字列にする。</summary>
    static string FormatTime(float seconds)
    {
        int centiseconds = Mathf.FloorToInt(seconds * 100f);
        return $"{centiseconds / 6000}:{centiseconds / 100 % 60:00}.{centiseconds % 100:00}";
    }

    void OnNextClicked()
    {
        AudioManager.TryPlaySe(s => s.UiSubmit);
        GameManager.Instance.GoToNextStage();
    }

    void OnRetryClicked()
    {
        AudioManager.TryPlaySe(s => s.UiSubmit);
        GameManager.Instance.RestartStage();
    }

    void OnTitleClicked()
    {
        AudioManager.TryPlaySe(s => s.UiSubmit);
        GameManager.Instance.GoToTitle();
    }
}
