using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// ゲーム全体の入力窓口。シーンに置かなくても起動時に自動で生成される。
///
/// 使い方:
///   var input = InputManager.Instance;
///   Vector2 move = input.Move;               // 毎フレーム読む値
///   if (input.JumpPressedThisFrame) { ... }  // このフレームに押されたか
///   input.JumpPressed += OnJump;             // イベントで受け取る（OnDisable で -= を忘れずに）
///   input.SetMode(InputManager.Mode.UI);     // メニューを開いたらUI入力へ
///
/// キー割り当ては Assets/Resources/Input/GameControls.inputactions を編集する。
/// </summary>
[DefaultExecutionOrder(-1000)]
public sealed class InputManager : MonoBehaviour
{
    public const string ResourcePath = "Input/GameControls";
    const string BindingSaveKey = "Input.BindingOverrides";

    public enum Mode { Player, UI, None }
    public enum Scheme { KeyboardMouse, Gamepad }

    public static InputManager Instance { get; private set; }

    // ---------------- 状態 ----------------

    public InputActionAsset Asset { get; private set; }
    public Mode CurrentMode { get; private set; } = Mode.None;
    public Scheme CurrentScheme { get; private set; } = Scheme.KeyboardMouse;

    // ---------------- 値（ポーリング用） ----------------

    public Vector2 Move => move.ReadValue<Vector2>();
    /// <summary>マウスはピクセル移動量、パッドはスティック値(-1..1)。CurrentScheme で感度を分けること。</summary>
    public Vector2 Look => look.ReadValue<Vector2>();

    public bool JumpHeld => jump.IsPressed();
    public bool AttackHeld => attack.IsPressed();
    public bool SprintHeld => sprint.IsPressed();

    public bool JumpPressedThisFrame => jump.WasPressedThisFrame();
    public bool AttackPressedThisFrame => attack.WasPressedThisFrame();
    public bool InteractPressedThisFrame => interact.WasPressedThisFrame();
    public bool PausePressedThisFrame => pause.WasPressedThisFrame();

    // ---------------- イベント ----------------

    public event Action JumpPressed;
    public event Action AttackPressed;
    public event Action InteractPressed;
    /// <summary>Player モードでポーズボタンが押された。</summary>
    public event Action PausePressed;
    /// <summary>UI モードでキャンセル（Esc / B / Start）が押された。</summary>
    public event Action CancelPressed;

    public event Action<Mode> ModeChanged;
    /// <summary>キーボード⇔パッドの切り替え。ボタンアイコンの差し替えなどに使う。</summary>
    public event Action<Scheme> SchemeChanged;

    InputActionMap playerMap, uiMap;
    InputAction move, look, jump, attack, interact, sprint, pause, cancel;

    // ---------------- 起動 ----------------

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        if (Instance != null) return;

        var asset = Resources.Load<InputActionAsset>(ResourcePath);
        if (asset == null)
        {
            Debug.LogError($"[InputManager] Resources/{ResourcePath}.inputactions が見つかりません。");
            return;
        }

        var go = new GameObject("[InputManager]");
        DontDestroyOnLoad(go);
        go.AddComponent<InputManager>().Initialize(asset);
    }

    void Initialize(InputActionAsset asset)
    {
        Instance = this;
        Asset = asset;

        playerMap = asset.FindActionMap("Player", throwIfNotFound: true);
        uiMap = asset.FindActionMap("UI", throwIfNotFound: true);

        move = playerMap.FindAction("Move", true);
        look = playerMap.FindAction("Look", true);
        jump = playerMap.FindAction("Jump", true);
        attack = playerMap.FindAction("Attack", true);
        interact = playerMap.FindAction("Interact", true);
        sprint = playerMap.FindAction("Sprint", true);
        pause = playerMap.FindAction("Pause", true);
        cancel = uiMap.FindAction("Cancel", true);

        jump.performed += OnJump;
        attack.performed += OnAttack;
        interact.performed += OnInteract;
        pause.performed += OnPause;
        cancel.performed += OnCancel;

        foreach (var map in asset.actionMaps)
        {
            map.actionTriggered += OnAnyAction;
        }

        LoadBindings();
        SetMode(Mode.Player);
    }

    void OnDestroy()
    {
        if (Instance != this) return;

        jump.performed -= OnJump;
        attack.performed -= OnAttack;
        interact.performed -= OnInteract;
        pause.performed -= OnPause;
        cancel.performed -= OnCancel;
        foreach (var map in Asset.actionMaps)
        {
            map.actionTriggered -= OnAnyAction;
        }

        Asset.Disable();
        Instance = null;
    }

    // ---------------- モード切り替え ----------------

    /// <summary>
    /// Player: ゲーム操作 / UI: メニュー操作 / None: 入力を全部止める（演出中など）
    /// </summary>
    public void SetMode(Mode mode)
    {
        if (CurrentMode == mode) return;
        CurrentMode = mode;

        playerMap.Disable();
        uiMap.Disable();
        switch (mode)
        {
            case Mode.Player: playerMap.Enable(); break;
            case Mode.UI: uiMap.Enable(); break;
        }

        ModeChanged?.Invoke(mode);
    }

    // ---------------- キーコンフィグ ----------------

    /// <summary>リバインドした内容を保存する（キーコンフィグ画面の「決定」で呼ぶ）。</summary>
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

    void OnJump(InputAction.CallbackContext _) => JumpPressed?.Invoke();
    void OnAttack(InputAction.CallbackContext _) => AttackPressed?.Invoke();
    void OnInteract(InputAction.CallbackContext _) => InteractPressed?.Invoke();
    void OnPause(InputAction.CallbackContext _) => PausePressed?.Invoke();
    void OnCancel(InputAction.CallbackContext _) => CancelPressed?.Invoke();

    void OnAnyAction(InputAction.CallbackContext ctx)
    {
        if (ctx.control == null) return;
        var scheme = ctx.control.device is Gamepad ? Scheme.Gamepad : Scheme.KeyboardMouse;
        if (scheme == CurrentScheme) return;
        CurrentScheme = scheme;
        SchemeChanged?.Invoke(scheme);
    }
}
