using TMPro;
using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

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

    bool gameStarted;

    void OnEnable()
    {
        // TODO: InputManager.Instance の PlayerJoined / PlayerLeft を購読し、
        //       参加済みの人のぶんも含めて全スロットを UpdateSlotView する。
        gameStarted = false;

        if (InputManager.Instance == null)
        {
            Debug.LogError("[PlayerJoinUI] InputManagerがありません。");
            return;
        }

        InputManager.Instance.PlayerJoined += OnPlayerJoined;
        InputManager.Instance.PlayerLeft += OnPlayerLeft;

        for (int i = 0; i < slots.Length; i++)
            UpdateSlotView(i);

        UpdateReadyMessage();
    }

    void OnDisable()
    {
        // TODO: 購読を解除（InputManager.Instance が null のときに注意）。
        if (InputManager.Instance != null)
        {
            InputManager.Instance.PlayerJoined -= OnPlayerJoined;
            InputManager.Instance.PlayerLeft -= OnPlayerLeft;
        }
    }

    void Update()
    {
        // TODO: IsEveryoneReady() のとき、参加者の誰かが決定ボタンを押したら StartGame()。
        //       決定ボタンは仮。PlayerInputSlot に該当する操作が無ければ Action("Submit") 等で読む。
        if (gameStarted || !IsEveryoneReady())
            return;

        InputManager input = InputManager.Instance;

        if (input == null)
            return;

        foreach (PlayerInputSlot slot in input.Players)
        {
            if (!slot.IsJoined)
                continue;

            // GameControls.inputactions に Submit が必要
            if (slot.WasPressedThisFrame("Submit"))
            {
                StartGame();
                return;
            }
        }
    }

    void OnPlayerJoined(PlayerInputSlot slot)
    {
        // TODO: UpdateSlotView(slot.Index) と UpdateReadyMessage()。参加音を鳴らすならここで。
        UpdateSlotView(slot.Index);
        UpdateReadyMessage();

        if (AudioManager.Instance != null &&
            AudioManager.Instance.Library != null)
        {
            AudioManager.Instance.PlaySe(
                AudioManager.Instance.Library.GetJoinSe(slot.Index)
            );
        }
    }

    void OnPlayerLeft(PlayerInputSlot slot)
    {
        // TODO: UpdateSlotView(slot.Index) と UpdateReadyMessage()。
        UpdateSlotView(slot.Index);
        UpdateReadyMessage();
    }

    /// <summary>番号 index の枠の表示を、今の参加状態に合わせる。</summary>
    void UpdateSlotView(int index)
    {
        // TODO: GetPlayer(index).IsJoined なら joinedText、そうでなければ waitingText を表示。
        if (InputManager.Instance == null)
            return;

        if (index < 0 || index >= slots.Length)
            return;

        bool joined =
            InputManager.Instance.GetPlayer(index).IsJoined;

        SlotView view = slots[index];

        if (view.statusText != null)
            view.statusText.text = joined ? joinedText : waitingText;
    }

    void UpdateReadyMessage()
    {
        // TODO: readyMessage を IsEveryoneReady() のときだけ表示。
        if (readyMessage != null)
            readyMessage.SetActive(IsEveryoneReady());
    }

    /// <summary>必要な人数（MaxPlayers）が全員参加しているか。</summary>
    bool IsEveryoneReady()
    {
        // TODO: InputManager.Instance.JoinedCount >= MaxPlayers。
        if (InputManager.Instance == null)
            return false;

        return InputManager.Instance.JoinedCount >=
               InputManager.Instance.MaxPlayers;
        //return false;
    }

    void StartGame()
    {
        // TODO: GameManager.Instance.StartFirstStage()。二重に呼ばれないよう注意。
        if (gameStarted)
            return;

        if (!IsEveryoneReady())
            return;

        gameStarted = true;

        if (GameManager.Instance != null)
            GameManager.Instance.StartFirstStage();
    }
}
