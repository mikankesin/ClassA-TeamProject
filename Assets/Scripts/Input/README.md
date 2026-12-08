# 入力システム（Input）

ゲームの操作はここで管理しています。**キー割り当ては仮です。** ゲームの操作が決まったら、このページの手順で変更してください。

| ファイル | 役割 |
|---|---|
| `Assets/Resources/Input/GameControls.inputactions` | キー割り当て（どのボタンで何をするか） |
| `PlayerInputSlot.cs` | プレイヤー1人分の入力。ゲーム側のコードはここから値を読む |
| `InputManager.cs` | プレイヤーの参加、デバイスの割り当て、人数の設定 |

---

## いまの操作（仮）

| 操作 | キーボード1人 | キーボード左（分割時） | キーボード右（分割時） | ゲームパッド |
|---|---|---|---|---|
| 移動 Move | WASD / 矢印 | WASD | 矢印キー | 左スティック |
| 視点 Look | マウス | なし | なし | 右スティック |
| ジャンプ Jump | Space | Space | Enter | A（下） |
| 攻撃 Attack | 左クリック | F | 右Ctrl | X（左） |
| 調べる Interact | E | E | 右Shift | Y（上） |
| ダッシュ Sprint | 左Shift | 左Shift | `/` | 左スティック押し込み |
| ポーズ Pause | Esc | Esc | Backspace | Start |

UI（メニュー）: 決定 = Space / Enter / A、戻る = Esc / Backspace / B / Start

---

## ゲーム側での使い方

```csharp
var input = InputManager.Instance;

// プレイヤーが参加したらキャラを出す
input.PlayerJoined += slot => SpawnCharacter(slot.Index);

// キャラ側では自分の番号の入力だけを読む
var me = input.GetPlayer(playerIndex);
if (me.IsJoined)
{
    Vector2 move = me.Move;
    if (me.JumpPressedThisFrame) Jump();
}

input.SetModeAll(InputMode.UI);  // ポーズ時は全員メニュー操作へ
input.JoiningEnabled = false;    // ゲーム中は途中参加させない
input.SetMaxPlayers(1);          // 1人用: どのデバイスでも 1P を操作できる
```

---

## 操作の変え方

### 1. キーを変えるだけ（コードの変更なし）

1. Unity で `GameControls.inputactions` をダブルクリックして開く
2. 変えたいバインディングを選び、Path を変更する
3. 「Save Asset」を押す

**バインディングには「どのスキームで使うか」のチェックがあります（Use in control scheme）。**
- `Keyboard&Mouse` … キーボード1人のとき
- `KeyboardLeft` / `KeyboardRight` … キーボードを2人で分けるとき
- `Gamepad` … ゲームパッド

1つのキーに複数チェックしてよいです（例: WASD は `Keyboard&Mouse` と `KeyboardLeft` の両方）。
**`KeyboardRight` にチェックしたキーを押すと「右側の人」として参加します。** 左右でキーが重ならないようにしてください。

### 2. 操作を増やす（例: 回避 Dodge）

1. `GameControls.inputactions` の Player マップにアクション `Dodge` を追加し、キーを割り当てて保存
2. すぐ試したいだけなら、コードの変更なしで読めます:
   ```csharp
   if (me.WasPressedThisFrame("Dodge")) Dodge();
   ```
3. 正式に使うなら `PlayerInputSlot.cs` の「▼ 操作の定義」に追加する（`jump` の書き方を真似する）:
   - フィールド: `readonly InputAction ... dodge;`
   - コンストラクタ: `dodge = playerMap.FindAction("Dodge", true);`
   - 値: `public bool DodgePressedThisFrame => Ready && dodge.WasPressedThisFrame();`
   - イベントがほしいなら `event Action DodgePressed` を作り、コンストラクタで `+=`、`Dispose()` で `-=`

### 3. 操作を消す（例: 視点 Look を使わない）

1. `PlayerInputSlot.cs` から `Look` プロパティ、`look` フィールド、`FindAction("Look")` を消す
2. `GameControls.inputactions` から `Look` アクションを消して保存
3. コンパイルエラーが出た場所（`Look` を使っていたコード）を直す

### 4. 人数・キーボードの使い方を変える

`InputManager.cs` の「▼ 調整用の設定」を変えます。

| 設定 | 意味 |
|---|---|
| `DefaultMaxPlayers` | 起動時の最大人数。1人用ゲームなら `1` |
| `DefaultSplitKeyboard` | `true`: キーボードを左右2人で分ける / `false`: キーボード + マウスで1人（マウスで視点を動かすなら `false`） |
| `SlotCount` | 枠の上限（4人より多くしたいとき） |

ゲーム中に変えたいときは `SetMaxPlayers(n)` や `SplitKeyboard = false` を呼んでください。

### 5. 操作モードを増やす（例: 乗り物 Vehicle）

1. `GameControls.inputactions` に新しいアクションマップ `Vehicle` を作る
2. `PlayerInputSlot.cs` の `InputMode` に `Vehicle` を追加し、`ApplyMode()` で `Vehicle` マップを有効にする処理を足す

---

## 注意

- **2人以上のモードでは、1P もボタンを押すまで参加しません。** テスト中は `SetMaxPlayers(1)` にすると楽です。
- キーボード分割のときはマウスを使いません。
- 2人でメニューを操作するなら、EventSystem をプレイヤーごとに分ける必要があります（`MultiplayerEventSystem`）。
- 「Edit > Project Settings > Player > Active Input Handling」は **Input System Package (New)** にしてください。
