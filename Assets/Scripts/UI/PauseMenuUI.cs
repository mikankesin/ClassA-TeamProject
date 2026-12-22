using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ポーズメニュー。GameManager の状態が Paused になったら表示する。
/// 各ステージシーン（またはシーンをまたいで残る UI）の Canvas に付ける。
/// </summary>
public class PauseMenuUI : MonoBehaviour
{
    [Tooltip("メニュー全体（表示 / 非表示を切り替える）。このスクリプトを付けたオブジェクト自身は入れないこと")]
    [SerializeField] GameObject panel;

    [SerializeField] Button resumeButton;
    [SerializeField] Button restartButton;
    [SerializeField] Button titleButton;

    void OnEnable()
    {
        resumeButton.onClick.AddListener(OnResumeClicked);
        restartButton.onClick.AddListener(OnRestartClicked);
        titleButton.onClick.AddListener(OnTitleClicked);
        if (GameManager.Instance != null) GameManager.Instance.StateChanged += OnGameStateChanged;
        Hide();
    }

    void OnDisable()
    {
        resumeButton.onClick.RemoveListener(OnResumeClicked);
        restartButton.onClick.RemoveListener(OnRestartClicked);
        titleButton.onClick.RemoveListener(OnTitleClicked);
        if (GameManager.Instance != null) GameManager.Instance.StateChanged -= OnGameStateChanged;
    }

    void OnGameStateChanged(GameState previous, GameState current)
    {
        if (current == GameState.Paused)
        {
            AudioManager.TryPlaySe(s => s.UiPause);
            Show();
        }
        else if (previous == GameState.Paused)
        {
            Hide();
        }
    }

    public void Show()
    {
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
    }

    public void Hide() => panel.SetActive(false);

    void OnResumeClicked()
    {
        AudioManager.TryPlaySe(s => s.UiCancel);
        GameManager.Instance.ResumeGame();
    }

    void OnRestartClicked()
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
