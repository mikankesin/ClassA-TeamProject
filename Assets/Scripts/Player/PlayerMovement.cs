using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

/// <summary>
/// プレイヤーを実際に動かす（見下ろし視点・地面の上を XZ 平面で移動）。
/// 入力は直接読まない。PlayerController から Move() を呼んでもらう。
///
/// 動かし方（CharacterController / Rigidbody）は担当者が決めてよい。
///   CharacterController … 壁に沿って滑らせやすい。押す・押されるは自前で書く必要あり。
///   Rigidbody           … 箱を押す等の物理と相性がよい。回転は Freeze しておく。
/// 決めたら、このクラスに [RequireComponent(typeof(...))] を付けること。
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("移動")]
    [Tooltip("歩く速さ（m/秒）")]
    [SerializeField] float moveSpeed = 4f;

    [Tooltip("最高速度に達するまでの加速の強さ。大きいほどキビキビ動く")]
    [SerializeField] float acceleration = 30f;

    [Header("向き")]
    [Tooltip("進行方向へ向く速さ（度/秒）")]
    [SerializeField] float turnSpeed = 720f;

    /// <summary>今の移動速度（ワールド座標、m/秒）。アニメーションの切り替え等に使う。</summary>
    public Vector3 Velocity { get; private set; }

    /// <summary>動いているか。</summary>
    public bool IsMoving => Velocity.sqrMagnitude > 0.01f;

    Vector2 moveInput;
    CharacterController controller;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        // TODO: CharacterController か Rigidbody を GetComponent して覚えておく。
    }

    /// <summary>
    /// 毎フレーム PlayerController から呼ばれる。input は -1..1 の2D入力（x=左右, y=奥手前）。
    /// ここでは入力を覚えるだけにして、実際の移動は FixedUpdate / Update で行う。
    /// </summary>
    public void Move(Vector2 input)
    {
        moveInput = Vector2.ClampMagnitude(input, 1f);
        // TODO: moveInput に保存する。
    }

    /// <summary>その場で止める（入力も速度も 0 にする）。</summary>
    public void Stop()
    {
        moveInput = Vector2.zero;
        Velocity = Vector3.zero;
        // TODO: moveInput と Velocity を 0 にする。Rigidbody なら速度も 0 に。
    }

    void FixedUpdate()
    {
        Vector3 direction = InputToWorldDirection(moveInput);

        Vector3 targetVelocity = direction * moveSpeed;

        Velocity = Vector3.MoveTowards(
            Velocity,
            targetVelocity,
            acceleration * Time.fixedDeltaTime
        );

        Vector3 movement = Velocity * Time.fixedDeltaTime;

        if (controller != null && controller.enabled)
        {
            controller.Move(movement);
        }

        if (Velocity.sqrMagnitude > 0.01f)
        {
            FaceDirection(Velocity);
        }
        // TODO: 1. InputToWorldDirection(moveInput) で進む方向を出す
        //       2. 目標速度 = 方向 × moveSpeed、Velocity を acceleration で近づける
        //       3. CharacterController.Move / Rigidbody で実際に動かす
        //       4. 動いていれば FaceDirection() で進行方向を向く
    }

    /// <summary>
    /// 2D入力をワールドの移動方向（XZ 平面、長さ 0..1）に変換する。
    /// カメラは真上〜斜め上から固定で見下ろすので、基本は (x, 0, y) でよい。
    /// カメラを回転させる仕様になったら、カメラの向き基準に変える。
    /// </summary>
    Vector3 InputToWorldDirection(Vector2 input)
    {
        Vector3 direction = new Vector3(input.x,0f,input.y);

        return Vector3.ClampMagnitude(direction, 1f);
        // TODO: new Vector3(input.x, 0, input.y) を返す（斜め入力で速くならないよう長さ 1 以下に）。
        
    }

    /// <summary>指定した方向（XZ 平面）へ turnSpeed でなめらかに向く。</summary>
    void FaceDirection(Vector3 direction)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.fixedDeltaTime
        );
        // TODO: Quaternion.LookRotation と Quaternion.RotateTowards で回転させる。
    }
}
