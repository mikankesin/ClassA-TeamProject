using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using UnityEngine.InputSystem.Utilities;

/// <summary>
/// ゲーム全体の入力窓口（ローカル複数人対応）。シーンに置かなくても起動時に自動で生成される。
///
/// ■ 参加の仕組み（MaxPlayers が 2 以上のとき）
///   誰にも使われていないデバイスのボタンを押すと、空いている枠に参加する。最初に押した人が 1P、次が 2P。
///   ・ゲームパッド: 1台で1人。
///   ・キーボード (SplitKeyboard = true):  左半分と右半分で2人まで。押したキーがどちら側かで決まる。
///                                          どのキーが右側かは inputactions の "KeyboardRight" グループで決まる。
///   ・キーボード (SplitKeyboard = false): キーボード + マウスで1人。
///
/// ■ 1人モード（SetMaxPlayers(1)）
///   1P が起動時に自動で参加し、全デバイス・全キーで操作できる。
///
/// 使い方:
///   var p1 = InputManager.Instance.GetPlayer(0);
///   if (p1.IsJoined) { Vector2 move = p1.Move; }
///   InputManager.Instance.PlayerJoined += slot => SpawnCharacter(slot);
///   InputManager.Instance.SetModeAll(InputMode.UI);   // ポーズ時など
///
/// 操作（キー割り当て・アクション）の変え方は Assets/Scripts/Input/README.md を参照。
/// </summary>
[DefaultExecutionOrder(-1000)]
public sealed class InputManager : MonoBehaviour
{
    // ====================================================================
    //  ▼ 調整用の設定（ゲームの仕様が決まったらここを変える）
    // ====================================================================

    public const string ResourcePath = "Input/GameControls";
    /// <summary>枠の最大数。4人以上にしたいときはここを増やす。</summary>
    public const int SlotCount = 4;
    /// <summary>起動時の最大人数。1人用ゲームなら 1 にする。</summary>
    public const int DefaultMaxPlayers = 2;
    /// <summary>
    /// 起動時にキーボードを2人で分けるか。
    /// true: 左右で2人（マウスは使わない） / false: キーボード + マウスで1人。
    /// マウスで視点を動かすゲームなら false にする。
    /// </summary>
    public const bool DefaultSplitKeyboard = true;

    // ====================================================================

    public static InputManager Instance { get; private set; }

    // ---------------- 状態 ----------------

    /// <summary>今参加できる最大人数（1 なら1人モード）。</summary>
    public int MaxPlayers { get; private set; }
    /// <summary>false にすると新しいプレイヤーが参加できなくなる（ゲーム中など）。</summary>
    public bool JoiningEnabled { get; set; } = true;
    /// <summary>キーボードを左右2人で分けるか。変更はこれから参加する人にだけ効く。</summary>
    public bool SplitKeyboard { get; set; } = DefaultSplitKeyboard;

    public IReadOnlyList<PlayerInputSlot> Players => slots;
    public int JoinedCount => slots.Count(s => s.IsJoined);

    public PlayerInputSlot GetPlayer(int index) => slots[index];

    // ---------------- イベント ----------------

    public event Action<PlayerInputSlot> PlayerJoined;
    public event Action<PlayerInputSlot> PlayerLeft;
    /// <summary>プレイヤーのコントローラーが抜けた（再接続を促す表示などに使う）。</summary>
    public event Action<PlayerInputSlot> PlayerDeviceLost;
    /// <summary>抜けたコントローラーが再接続され、同じプレイヤーに戻った。</summary>
    public event Action<PlayerInputSlot> PlayerDeviceRegained;

    PlayerInputSlot[] slots;
    IDisposable joinListener;
    readonly List<string> rightKeyboardPaths = new List<string>();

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

    void Initialize(InputActionAsset source)
    {
        Instance = this;

        CacheRightKeyboardKeys(source);

        slots = new PlayerInputSlot[SlotCount];
        for (int i = 0; i < SlotCount; i++)
        {
            slots[i] = new PlayerInputSlot(i, source);
        }

        InputUser.onChange += OnUserChange;
        SetMaxPlayers(DefaultMaxPlayers);
    }

    void OnDestroy()
    {
        if (Instance != this) return;

        StopListening();
        InputUser.onChange -= OnUserChange;
        foreach (var slot in slots) slot.Dispose();
        Instance = null;
    }

    // ---------------- 人数設定 ----------------

    /// <summary>
    /// 最大人数を変える。1 にすると1人モード（全デバイスで 1P を操作）。
    /// 減らした場合、はみ出したプレイヤーは退出する。
    /// </summary>
    public void SetMaxPlayers(int count)
    {
        count = Mathf.Clamp(count, 1, SlotCount);
        var wasSolo = MaxPlayers == 1;
        MaxPlayers = count;

        if (count == 1)
        {
            StopListening();
            for (int i = 1; i < SlotCount; i++) LeavePlayer(i);
            if (!wasSolo || !slots[0].IsJoined)
            {
                var wasJoined = slots[0].IsJoined;
                slots[0].JoinSolo();
                if (!wasJoined) PlayerJoined?.Invoke(slots[0]);
            }
            return;
        }

        // 1人モードから戻るときは 1P も一度外して、ボタンを押し直してもらう
        if (wasSolo) LeavePlayer(0);
        for (int i = count; i < SlotCount; i++) LeavePlayer(i);
        StartListening();
    }

    /// <summary>プレイヤーを退出させる（デバイスの割り当ても外れる）。</summary>
    public void LeavePlayer(int index)
    {
        var slot = slots[index];
        if (!slot.IsJoined) return;
        slot.Leave();
        PlayerLeft?.Invoke(slot);
    }

    /// <summary>参加中の全員のモードを切り替える。</summary>
    public void SetModeAll(InputMode mode)
    {
        foreach (var slot in slots) slot.SetMode(mode);
    }

    // ---------------- 参加処理 ----------------

    void StartListening()
    {
        // ボタンが「押された」ときだけ呼ばれる（スティックのブレやマウス移動では呼ばれない）
        joinListener ??= InputSystem.onAnyButtonPress.Call(OnAnyButtonPress);
    }

    void StopListening()
    {
        joinListener?.Dispose();
        joinListener = null;
    }

    void OnAnyButtonPress(InputControl control)
    {
        if (!JoiningEnabled || MaxPlayers <= 1) return;

        var slot = slots.Take(MaxPlayers).FirstOrDefault(s => !s.IsJoined);
        if (slot == null) return;

        var device = control.device;
        InputDevice[] devices;
        InputScheme scheme;

        if (device is Gamepad)
        {
            if (IsPaired(device)) return;
            devices = new[] { device };
            scheme = InputScheme.Gamepad;
        }
        else if (device is Keyboard && SplitKeyboard)
        {
            // 押したキーが右側か左側かで、どちらの半分で参加するか決める
            scheme = IsRightKeyboardKey(control) ? InputScheme.KeyboardRight : InputScheme.KeyboardLeft;
            if (IsSchemeInUse(scheme) || IsSchemeInUse(InputScheme.KeyboardMouse)) return;
            devices = new[] { device };
        }
        else if ((device is Keyboard || device is Mouse) && !SplitKeyboard)
        {
            if (IsSchemeInUse(InputScheme.KeyboardMouse) ||
                IsSchemeInUse(InputScheme.KeyboardLeft) ||
                IsSchemeInUse(InputScheme.KeyboardRight)) return;
            devices = new InputDevice[] { Keyboard.current, Mouse.current }
                .Where(d => d != null)
                .ToArray();
            scheme = InputScheme.KeyboardMouse;
        }
        else
        {
            return; // キーボード分割中のマウス、タッチ、ジョイスティックなどは対象外
        }

        slot.Join(devices, scheme);
        Debug.Log($"[InputManager] {slot.Number}P が参加しました: {scheme} ({string.Join(", ", slot.Devices.Select(d => d.displayName))})");
        PlayerJoined?.Invoke(slot);
    }

    static bool IsPaired(InputDevice device) => InputUser.FindUserPairedToDevice(device) != null;

    bool IsSchemeInUse(InputScheme scheme) => slots.Any(s => s.IsJoined && s.CurrentScheme == scheme);

    /// <summary>
    /// inputactions の "KeyboardRight" グループに入っているキーを覚えておく。
    /// 右側のキーを変えたいときは inputactions を編集するだけでよい（ここは変更不要）。
    /// </summary>
    void CacheRightKeyboardKeys(InputActionAsset source)
    {
        var group = PlayerInputSlot.SchemeName(InputScheme.KeyboardRight);
        rightKeyboardPaths.Clear();
        foreach (var map in source.actionMaps)
        {
            foreach (var binding in map.bindings)
            {
                if (binding.isComposite || string.IsNullOrEmpty(binding.effectivePath)) continue;
                var groups = binding.groups?.Split(';') ?? Array.Empty<string>();
                if (groups.Contains(group)) rightKeyboardPaths.Add(binding.effectivePath);
            }
        }
    }

    bool IsRightKeyboardKey(InputControl control) =>
        rightKeyboardPaths.Any(path => InputControlPath.Matches(path, control));

    // ---------------- デバイスの抜き差し ----------------

    void OnUserChange(InputUser user, InputUserChange change, InputDevice device)
    {
        var slot = slots.FirstOrDefault(s => s.IsJoined && s.User == user);
        if (slot == null) return;

        switch (change)
        {
            case InputUserChange.DeviceLost:
                Debug.Log($"[InputManager] {slot.Number}P のデバイスが切断されました: {device?.displayName}");
                PlayerDeviceLost?.Invoke(slot);
                break;
            case InputUserChange.DeviceRegained:
                Debug.Log($"[InputManager] {slot.Number}P のデバイスが再接続されました: {device?.displayName}");
                PlayerDeviceRegained?.Invoke(slot);
                break;
        }
    }
}
