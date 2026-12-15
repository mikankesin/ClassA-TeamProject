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

    void OnEnable()
    {
        // TODO: InputManager.Instance の PlayerJoined / PlayerLeft を購読し、
        //       参加済みの人のぶんも含めて全スロットを UpdateSlotView する。
    }

    void OnDisable()
    {
        // TODO: 購読を解除（InputManager.Instance が null のときに注意）。
    }

    void Update()
    {
        // TODO: IsEveryoneReady() のとき、参加者の誰かが決定ボタンを押したら StartGame()。
        //       決定ボタンは仮。PlayerInputSlot に該当する操作が無ければ Action("Submit") 等で読む。
    }

    void OnPlayerJoined(PlayerInputSlot slot)
    {
        // TODO: UpdateSlotView(slot.Index) と UpdateReadyMessage()。参加音を鳴らすならここで。
    }

    void OnPlayerLeft(PlayerInputSlot slot)
    {
        // TODO: UpdateSlotView(slot.Index) と UpdateReadyMessage()。
    }

    /// <summary>番号 index の枠の表示を、今の参加状態に合わせる。</summary>
    void UpdateSlotView(int index)
    {
        // TODO: GetPlayer(index).IsJoined なら joinedText、そうでなければ waitingText を表示。
    }

    void UpdateReadyMessage()
    {
        // TODO: readyMessage を IsEveryoneReady() のときだけ表示。
    }

    /// <summary>必要な人数（MaxPlayers）が全員参加しているか。</summary>
    bool IsEveryoneReady()
    {
        // TODO: InputManager.Instance.JoinedCount >= MaxPlayers。
        return false;
    }

    void StartGame()
    {
        // TODO: GameManager.Instance.StartFirstStage()。二重に呼ばれないよう注意。
    }
}
