using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using UnityEngine.InputSystem.Utilities;
using Object = UnityEngine.Object;

public enum InputMode { Player, UI, None }

/// <summary>
/// どのデバイス構成で操作しているか。
/// 名前は GameControls.inputactions の「Control Scheme」と対応している（SchemeName を参照）。
/// </summary>
public enum InputScheme
{
    /// <summary>キーボード全体 + マウス（1人で使う）</summary>
    KeyboardMouse,
    /// <summary>キーボード左半分（WASD 側）。キーボード1台を2人で分けるとき。</summary>
    KeyboardLeft,
    /// <summary>キーボード右半分（矢印キー側）。キーボード1台を2人で分けるとき。</summary>
    KeyboardRight,
    Gamepad,
}

/// <summary>
/// プレイヤー1人分の入力。InputManager.Instance.GetPlayer(i) で取得する。
/// プレイヤーごとに .inputactions を複製し、割り当てられたデバイスの入力だけを受け取る。
/// 未参加 (IsJoined == false) の間は値はすべて 0 / false、イベントも来ない。
///
/// ─── 操作を変えたいとき（詳しくは Assets/Scripts/Input/README.md） ───
///  ・キーを変えるだけ      → GameControls.inputactions を Unity で開いて編集。コードの変更は不要。
///  ・操作を増やす / 消す   → inputactions にアクションを追加したあと、
///                            下の「▼ 操作の定義」の3か所（値 / 押した瞬間 / イベント）を真似して追加。
///                            急ぎなら Action("名前") / ReadValue&lt;T&gt;("名前") でコード変更なしでも読める。
/// </summary>
public sealed class PlayerInputSlot
{
    /// <summary>InputScheme → inputactions 上の Control Scheme 名。スキーム名を変えたらここも直す。</summary>
    public static string SchemeName(InputScheme scheme) => scheme switch
    {
        InputScheme.KeyboardMouse => "Keyboard&Mouse",
        InputScheme.KeyboardLeft => "KeyboardLeft",
        InputScheme.KeyboardRight => "KeyboardRight",
        InputScheme.Gamepad => "Gamepad",
        _ => throw new ArgumentOutOfRangeException(nameof(scheme)),
    };

    public int Index { get; }
    /// <summary>表示用の番号（1P, 2P...）</summary>
    public int Number => Index + 1;
    public bool IsJoined { get; private set; }
    public InputActionAsset Asset { get; }
    public InputUser User { get; private set; }
    public InputMode CurrentMode { get; private set; } = InputMode.Player;
    public InputScheme CurrentScheme { get; private set; } = InputScheme.KeyboardMouse;

    /// <summary>このプレイヤーに割り当てられているデバイス。</summary>
    public ReadOnlyArray<InputDevice> Devices => User.valid ? User.pairedDevices : default;

    // ====================================================================
    //  ▼ 操作の定義（ゲームの操作が決まったら、ここを増やす / 消す / 名前を変える）
    //    アクション名は GameControls.inputactions の Player マップと一致させること。
    // ====================================================================

    //    確定しているのは「見下ろし視点」と「移動（Move）」だけ。
    //    それ以外（走る・押す引く・銃）は企画書の操作方法スライドを元にした【仮】。
    //    プレイヤーにできることが決まったら、ここを増やす / 消す。
    //    仮のパッド配置: B,Y=走る / A,X=押す・引く / LT=狙う / RT=撃つ / LB,RB=銃の能力切り替え

    // ---- 移動 ----

    /// <summary>移動。-1..1 の2D入力。見下ろしなので x=左右, y=奥手前 として使う。</summary>
    public Vector2 Move => move.ReadValue<Vector2>();
    /// <summary>走るボタンを押している間 true（パッド: B / Y）。</summary>
    public bool RunHeld => run.IsPressed();

    // ---- オブジェクトを押す / 引く（押している間つかむ想定） ----

    public bool GrabHeld => grab.IsPressed();
    public bool GrabPressedThisFrame => Ready && grab.WasPressedThisFrame();
    public bool GrabReleasedThisFrame => grab.WasReleasedThisFrame();

    // ---- 銃（ギミックはまだ仮。仕様が決まったらここを調整） ----

    /// <summary>狙うボタンを押している間 true（パッド: LT）。</summary>
    public bool AimHeld => aim.IsPressed();
    /// <summary>
    /// 狙う方向（パッドの右スティック、-1..1）。キーボードの人は常に 0 なので、
    /// 0 のときはキャラの向き（または Move）を使う、などゲーム側で決めること。
    /// </summary>
    public Vector2 AimStick => aimStick.ReadValue<Vector2>();
    /// <summary>
    /// マウスカーソルの画面座標（キーボード+マウスの人だけ）。
    /// 地面に Raycast して狙う位置を出す用。それ以外の人は 0。
    /// </summary>
    public Vector2 AimPoint => aimPoint.ReadValue<Vector2>();

    public bool FireHeld => fire.IsPressed();
    public bool FirePressedThisFrame => Ready && fire.WasPressedThisFrame();

    /// <summary>
    /// このフレームの能力切り替え。-1 = 前（LB）、+1 = 次（RB）、0 = なし。
    /// 能力が2つ（ワープ / 複製）だけなら、どちらでも「切り替え」として扱えばよい。
    /// </summary>
    public int SwitchAbilityThisFrame =>
        Ready && switchAbility.WasPressedThisFrame() ? Math.Sign(switchAbility.ReadValue<float>()) : 0;

    // ---- その他 ----

    public bool PausePressedThisFrame => Ready && pause.WasPressedThisFrame();

    // ---- イベント（OnEnable で +=、OnDisable で -= すること） ----

    public event Action GrabPressed;
    public event Action GrabReleased;
    public event Action FirePressed;
    /// <summary>能力切り替え。引数は -1（前）/ +1（次）。</summary>
    public event Action<int> AbilitySwitched;
    /// <summary>Player モードでポーズボタンが押された。</summary>
    public event Action PausePressed;
    /// <summary>UI モードでキャンセルが押された。</summary>
    public event Action CancelPressed;

    // ====================================================================
    //  ▲ 操作の定義ここまで
    // ====================================================================

    public event Action<InputMode> ModeChanged;
    /// <summary>キーボード⇔パッドの切り替え（1人モード時のみ起きる）。ボタンアイコンの差し替えに使う。</summary>
    public event Action<InputScheme> SchemeChanged;

    // ---- 汎用アクセス（新しいアクションを、専用プロパティを作る前に試すとき用） ----

    /// <summary>名前でアクションを取得。例: Action("Dodge").WasPressedThisFrame()</summary>
    public InputAction Action(string actionName) => Asset.FindAction(actionName, throwIfNotFound: true);
    /// <summary>名前で値を読む。例: ReadValue&lt;float&gt;("Throttle")</summary>
    public T ReadValue<T>(string actionName) where T : struct => Action(actionName).ReadValue<T>();
    /// <summary>名前で「押した瞬間」を読む。参加直後のフレームは false。</summary>
    public bool WasPressedThisFrame(string actionName) => Ready && Action(actionName).WasPressedThisFrame();

    // 操作を追加したら、ここに InputAction のフィールドを足す
    readonly InputActionMap playerMap, uiMap;
    readonly InputAction move, run, grab, aim, aimStick, aimPoint, fire, switchAbility, pause, cancel;

    bool solo;
    int joinedFrame = -1;

    // 参加したときに押したボタンが、そのままジャンプ等として扱われないようにする
    bool Ready => Time.frameCount != joinedFrame;

    string BindingSaveKey => $"Input.BindingOverrides.P{Number}";

    internal PlayerInputSlot(int index, InputActionAsset source)
    {
        Index = index;
        Asset = Object.Instantiate(source);
        Asset.name = $"{source.name}_P{Number}";

        playerMap = Asset.FindActionMap("Player", throwIfNotFound: true);
        uiMap = Asset.FindActionMap("UI", throwIfNotFound: true);

        // 操作を追加したら、ここで FindAction する（名前は inputactions と同じに）
        move = playerMap.FindAction("Move", true);
        run = playerMap.FindAction("Run", true);
        grab = playerMap.FindAction("Grab", true);
        aim = playerMap.FindAction("Aim", true);
        aimStick = playerMap.FindAction("AimStick", true);
        aimPoint = playerMap.FindAction("AimPoint", true);
        fire = playerMap.FindAction("Fire", true);
        switchAbility = playerMap.FindAction("SwitchAbility", true);
        pause = playerMap.FindAction("Pause", true);
        cancel = uiMap.FindAction("Cancel", true);

        // イベントを出したい操作は、ここと Dispose() の両方に書く
        grab.performed += OnGrab;
        grab.canceled += OnGrabReleased;
        fire.performed += OnFire;
        switchAbility.performed += OnSwitchAbility;
        pause.performed += OnPause;
        cancel.performed += OnCancel;
        foreach (var map in Asset.actionMaps) map.actionTriggered += OnAnyAction;

        Asset.Disable();
        LoadBindings();
    }

    // ---------------- 参加 / 退出（InputManager から呼ばれる） ----------------

    /// <summary>指定デバイスだけを使って参加する（複数人プレイ）。</summary>
    internal void Join(InputDevice[] devices, InputScheme scheme)
    {
        Leave();

        // キーボード分割では、同じキーボードが2人にペアリングされる。
        // どのキーに反応するかは Control Scheme（バインディンググループ）で分けている。
        var user = default(InputUser);
        foreach (var device in devices)
        {
            user = InputUser.PerformPairingWithDevice(device, user);
        }
        User = user;
        User.AssociateActionsWithUser(Asset);
        User.ActivateControlScheme(SchemeName(scheme));

        solo = false;
        CurrentScheme = scheme;
        IsJoined = true;
        joinedFrame = Time.frameCount;
        ApplyMode();
    }

    /// <summary>すべてのデバイス・すべてのキーで参加する（1人モード）。</summary>
    internal void JoinSolo()
    {
        Leave();
        Asset.devices = null;
        Asset.bindingMask = null;
        solo = true;
        IsJoined = true;
        ApplyMode();
    }

    internal void Leave()
    {
        Asset.Disable();
        if (User.valid) User.UnpairDevicesAndRemoveUser();
        User = default;
        IsJoined = false;
        solo = false;
    }

    internal void Dispose()
    {
        Leave();
        grab.performed -= OnGrab;
        grab.canceled -= OnGrabReleased;
        fire.performed -= OnFire;
        switchAbility.performed -= OnSwitchAbility;
        pause.performed -= OnPause;
        cancel.performed -= OnCancel;
        foreach (var map in Asset.actionMaps) map.actionTriggered -= OnAnyAction;
        Object.Destroy(Asset);
    }

    // ---------------- モード切り替え ----------------

    /// <summary>
    /// Player: ゲーム操作 / UI: メニュー操作 / None: 入力を全部止める（演出中など）
    /// アクションマップを増やしたら（例: 乗り物操作 "Vehicle"）、InputMode と ApplyMode に追加する。
    /// </summary>
    public void SetMode(InputMode mode)
    {
        if (CurrentMode == mode) return;
        CurrentMode = mode;
        ApplyMode();
        ModeChanged?.Invoke(mode);
    }

    void ApplyMode()
    {
        playerMap.Disable();
        uiMap.Disable();
        if (!IsJoined) return;

        switch (CurrentMode)
        {
            case InputMode.Player: playerMap.Enable(); break;
            case InputMode.UI: uiMap.Enable(); break;
        }
    }

    // ---------------- キーコンフィグ（プレイヤーごとに保存） ----------------

    public void SaveBindings()
    {
        PlayerPrefs.SetString(BindingSaveKey, Asset.SaveBindingOverridesAsJson());
        PlayerPrefs.Save();
    }

    public void LoadBindings()
    {
        var json = PlayerPrefs.GetString(BindingSaveKey, string.Empty);
        if (!string.IsNullOrEmpty(json)) Asset.LoadBindingOverridesFromJson(json);
    }

    public void ResetBindings()
    {
        Asset.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(BindingSaveKey);
    }

    // ---------------- コールバック ----------------

    void OnGrab(InputAction.CallbackContext _) { if (Ready) GrabPressed?.Invoke(); }
    void OnGrabReleased(InputAction.CallbackContext _) => GrabReleased?.Invoke();
    void OnFire(InputAction.CallbackContext _) { if (Ready) FirePressed?.Invoke(); }

    void OnSwitchAbility(InputAction.CallbackContext ctx)
    {
        if (!Ready) return;
        var direction = Math.Sign(ctx.ReadValue<float>());
        if (direction != 0) AbilitySwitched?.Invoke(direction);
    }
    void OnPause(InputAction.CallbackContext _) { if (Ready) PausePressed?.Invoke(); }
    void OnCancel(InputAction.CallbackContext _) { if (Ready) CancelPressed?.Invoke(); }

    void OnAnyAction(InputAction.CallbackContext ctx)
    {
        // 複数人プレイ中はデバイスが固定なので切り替えは起きない
        if (!solo || ctx.control == null) return;
        var scheme = ctx.control.device is Gamepad ? InputScheme.Gamepad : InputScheme.KeyboardMouse;
        if (scheme == CurrentScheme) return;
        CurrentScheme = scheme;
        SchemeChanged?.Invoke(scheme);
    }
}
