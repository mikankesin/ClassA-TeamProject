using TMPro;
using UnityEngine;

/// <summary>
/// 参加画面。Lobby シーンの Canvas に付ける。
/// 1P・2P の枠に「ボタンを押して参加」→「参加しました」を表示し、全員そろったらステージを始める。
/// 参加の仕組みそのものは InputManager が持っている（ここは表示とスタートだけ）。
/// </summary>
public class PlayerJoinUI : MonoBehaviour
{
    [System.Serializable]
    public class SlotView
    {
        [Tooltip("枠全体（参加したら色を変える等に使う）")]
        public GameObject root;
        [Tooltip("状態を表示するテキスト")]
        public TMP_Text statusText;
    }

    [Tooltip("0 番目 = 1P、1 番目 = 2P")]
    [SerializeField] SlotView[] slots;

    [Tooltip("全員そろったときに出す「スタート」の案内")]
    [SerializeField] GameObject readyMessage;

    [SerializeField] string waitingText = "ボタンを押して参加";
    [SerializeField] string joinedText = "参加しました！";

    bool started;

    void OnEnable()
    {
        var input = InputManager.Instance;
        input.PlayerJoined += OnPlayerJoined;
        input.PlayerLeft += OnPlayerLeft;

        // 決定（Submit）は UI モードでしか反応しない。これから参加する人にも効く
        input.SetModeAll(InputMode.UI);

        started = false;
        RefreshAll();
        AudioManager.TryPlayBgm(s => s.BgmLobby);
    }

    void OnDisable()
    {
        var input = InputManager.Instance;
        if (input == null) return; // ゲーム終了時は先に消えていることがある
        input.PlayerJoined -= OnPlayerJoined;
        input.PlayerLeft -= OnPlayerLeft;
    }

    void Update()
    {
        if (started || !IsEveryoneReady()) return;

        foreach (var slot in InputManager.Instance.Players)
        {
            // 参加するために押したボタンは、WasPressedThisFrame 側で無視される
            if (!slot.IsJoined || !slot.WasPressedThisFrame("Submit")) continue;
            StartGame();
            return;
        }
    }

    void OnPlayerJoined(PlayerInputSlot slot)
    {
        RefreshAll();
        AudioManager.TryPlaySe(s => s.GetJoinSe(slot.Index));
    }

    void OnPlayerLeft(PlayerInputSlot slot) => RefreshAll();

    /// <summary>全員の枠と「スタート」の案内を、今の参加状態に合わせる。</summary>
    void RefreshAll()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            bool joined = InputManager.Instance.GetPlayer(i).IsJoined;
            slots[i].statusText.text = joined ? joinedText : waitingText;
        }
        readyMessage.SetActive(IsEveryoneReady());
    }

    /// <summary>必要な人数（MaxPlayers）が全員参加しているか。</summary>
    static bool IsEveryoneReady() => InputManager.Instance.JoinedCount >= InputManager.Instance.MaxPlayers;

    void StartGame()
    {
        started = true;
        AudioManager.TryPlaySe(s => s.UiSubmit);
        InputManager.Instance.SetModeAll(InputMode.Player);
        GameManager.Instance.StartFirstStage();
    }
}
