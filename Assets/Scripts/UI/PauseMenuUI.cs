using UnityEngine;
using UnityEngine.UI;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

/// <summary>
/// ポーズメニュー。GameManager の状態が Paused になったら表示する。
/// 各ステージシーン（またはシーンをまたいで残る UI）の Canvas に付ける。
/// </summary>
public class PauseMenuUI : MonoBehaviour
{
    [Tooltip("メニュー全体（表示 / 非表示を切り替える）")]
    [SerializeField] GameObject panel;

    [SerializeField] Button resumeButton;
    [SerializeField] Button restartButton;
    [SerializeField] Button titleButton;

    void OnEnable()
    {
        // TODO: GameManager.Instance.StateChanged を購読、ボタンの onClick を登録。最初は Hide()。
        if (GameManager.Instance != null)
            GameManager.Instance.StateChanged += OnGameStateChanged;

        if (resumeButton != null)
            resumeButton.onClick.AddListener(OnResumeClicked);

        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);

        if (titleButton != null)
            titleButton.onClick.AddListener(OnTitleClicked);

        Hide();
    }

    void OnDisable()
    {
        // TODO: 購読と onClick の登録を解除。
        if (GameManager.Instance != null)
            GameManager.Instance.StateChanged -= OnGameStateChanged;

        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(OnResumeClicked);

        if (restartButton != null)
            restartButton.onClick.RemoveListener(OnRestartClicked);

        if (titleButton != null)
            titleButton.onClick.RemoveListener(OnTitleClicked);
    }

    void OnGameStateChanged(GameState previous, GameState current)
    {
        // TODO: current が Paused なら Show()、Paused から抜けたら Hide()。
        if (current == GameState.Paused)
            Show();
        else if (previous == GameState.Paused)
            Hide();
    }

    public void Show()
    {
        // TODO: panel を表示し、resumeButton を選択状態にする（EventSystem.current.SetSelectedGameObject）。
        if (panel != null)
            panel.SetActive(true);

        if (EventSystem.current != null &&
            resumeButton != null)
        {
            EventSystem.current.SetSelectedGameObject(
                resumeButton.gameObject
            );
        }
    }

    public void Hide()
    {
        // TODO: panel を非表示。
        if (panel != null)
            panel.SetActive(false);
    }

    void OnResumeClicked()
    {
        // TODO: GameManager.Instance.ResumeGame()。
        GameManager.Instance?.ResumeGame();
    }

    void OnRestartClicked()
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
