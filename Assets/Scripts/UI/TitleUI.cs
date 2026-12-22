using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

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
        // TODO: startButton / quitButton の onClick に OnStartClicked / OnQuitClicked を登録。
        //       EventSystem.current.SetSelectedGameObject(firstSelected) でパッド操作できるようにする。
        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);

        if (EventSystem.current != null &&
            firstSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(
                firstSelected.gameObject
            );
        }

        if (AudioManager.Instance != null &&
            AudioManager.Instance.Library != null)
        {
            AudioManager.Instance.PlayBgm(
                AudioManager.Instance.Library.BgmTitle
            );
        }
    }

    void OnDisable()
    {
        // TODO: onClick の登録を解除。
        if (startButton != null)
            startButton.onClick.RemoveListener(OnStartClicked);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(OnQuitClicked);
    }

    void OnStartClicked()
    {
        // TODO: GameManager.Instance.GoToLobby()。
        GameManager.Instance?.GoToLobby();
    }

    void OnQuitClicked()
    {
        // TODO: GameManager.Instance.QuitGame()。
        GameManager.Instance?.QuitGame();
    }
}
