using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// タイトル画面。Title シーンの Canvas に付ける。
/// ボタンの OnClick はコードで登録する（インスペクターで設定しなくてよい）。
/// </summary>
public class TitleUI : MonoBehaviour
{
    [SerializeField] Button startButton;
    [SerializeField] Button quitButton;

    [Tooltip("最初に選択状態にするボタン（パッドで操作するため）")]
    [SerializeField] Button firstSelected;

    void OnEnable()
    {
        startButton.onClick.AddListener(OnStartClicked);
        quitButton.onClick.AddListener(OnQuitClicked);
        AudioManager.TryPlayBgm(s => s.BgmTitle);
    }

    void OnDisable()
    {
        startButton.onClick.RemoveListener(OnStartClicked);
        quitButton.onClick.RemoveListener(OnQuitClicked);
    }

    void Start()
    {
        // EventSystem は OnEnable の時点ではまだ準備できていないことがあるので Start で選ぶ
        EventSystem.current.SetSelectedGameObject(firstSelected.gameObject);
    }

    void OnStartClicked()
    {
        AudioManager.TryPlaySe(s => s.UiSubmit);
        GameManager.Instance.GoToLobby();
    }

    void OnQuitClicked()
    {
        AudioManager.TryPlaySe(s => s.UiSubmit);
        GameManager.Instance.QuitGame();
    }
}
