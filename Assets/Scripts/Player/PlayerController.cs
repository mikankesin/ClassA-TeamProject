using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

/// <summary>
/// プレイヤー1人分の司令塔。
/// 入力（PlayerInputSlot）を読んで、PlayerMovement に「どう動くか」を伝える。
/// プレイヤーのプレハブのルートに付ける。PlayerSpawner が生成時に Initialize を呼ぶ。
///
/// 役割の分け方:
///   PlayerController … 入力を読む・何をするか決める（今は移動だけ）
///   PlayerMovement   … 実際に動かす（物理・速度・向き）
/// プレイヤーにできることが増えたら（押す・撃つ等）、ここから呼び出す形で追加していく。
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
public class PlayerController : MonoBehaviour
{
    /// <summary>このプレイヤーの番号（0 = 1P, 1 = 2P）。</summary>
    public int PlayerIndex { get; private set; } = -1;

    /// <summary>このプレイヤーの入力。Initialize されるまでは null。</summary>
    public PlayerInputSlot InputSlot { get; private set; }

    /// <summary>操作を受け付けるか。false の間は入力を無視して止まる（演出中・ゴール後など）。</summary>
    public bool CanControl { get; private set; } = true;

    PlayerMovement movement;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    /// <summary>
    /// PlayerSpawner から生成直後に呼ばれる。どのプレイヤーの入力を使うかを受け取る。
    /// </summary>
    public void Initialize(PlayerInputSlot input)
    {
        if (input == null)
            return;

        InputSlot = input;
        PlayerIndex = input.Index;

        CanControl = true;
        movement.Stop();

        // TODO: InputSlot と PlayerIndex（input.Index）を保存する。
        //       必要ならプレイヤー番号で色を変える等の初期化もここで。
    }

    void Update()
    {
        if (InputSlot == null ||
            !InputSlot.IsJoined ||
            !CanControl)
        {
            movement.Stop();
            return;
        }

        movement.Move(ReadMoveInput());
        // TODO: InputSlot が null / 未参加(IsJoined == false) / CanControl == false のときは止める。
        //       それ以外は ReadMoveInput() の結果を movement.Move() に渡す。
    }

    /// <summary>
    /// 入力から移動方向を読む。戻り値は -1..1 の2D入力（x=左右, y=奥手前）。
    /// </summary>
    Vector2 ReadMoveInput()
    {
        // TODO: InputSlot.Move を返す。
        //       スティックの小さなブレを無視したいなら、ここでデッドゾーン処理をする。
        return Vector2.zero;
    }

    /// <summary>操作の受け付けを切り替える。false にしたら、その場で止める。</summary>
    public void SetCanControl(bool canControl)
    {
        CanControl = canControl;

        if (!CanControl)
        {
            movement.Stop();
        }
        // TODO: CanControl を更新し、false なら movement.Stop() を呼ぶ。
    }
}
