using System.Collections.Generic;
using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

/// <summary>
/// プレイヤーが参加したらキャラを出し、退出したら消す。
/// シーンに1つ置く。1P は左の部屋、2P は右の部屋のスポーン地点に出す。
///
/// 流れ:
///   コントローラーのボタンを押す → InputManager.PlayerJoined → OnPlayerJoined
///   → SpawnPlayer でプレハブを生成 → PlayerController.Initialize(slot)
///   → TopDownCamera.AddTarget でカメラに映す
/// </summary>
public class PlayerSpawner : MonoBehaviour
{
    [Tooltip("プレイヤーのプレハブ（PlayerController と PlayerMovement が付いているもの）")]
    [SerializeField] PlayerController playerPrefab;

    [Tooltip("スポーン地点。0 番目 = 1P（左の部屋）、1 番目 = 2P（右の部屋）")]
    [SerializeField] Transform[] spawnPoints;

    [Tooltip("プレイヤーを映すカメラ")]
    [SerializeField] TopDownCamera topDownCamera;

    /// <summary>今出ているプレイヤー。キー = プレイヤー番号（0 = 1P）。</summary>
    readonly Dictionary<int, PlayerController> players = new Dictionary<int, PlayerController>();

    /// <summary>今出ているプレイヤーの一覧（他のスクリプトから参照する用）。</summary>
    public IReadOnlyDictionary<int, PlayerController> Players => players;

    void OnEnable()
    {
        if (InputManager.Instance == null)
        {
            Debug.LogError("[PlayerSpawner] InputManager が見つかりません。");
            return;
        }

        InputManager.Instance.PlayerJoined += OnPlayerJoined;
        InputManager.Instance.PlayerLeft += OnPlayerLeft;

        // すでに参加しているプレイヤーも生成する
        foreach (var slot in InputManager.Instance.Players)
        {
            if (slot.IsJoined)
            {
                SpawnPlayer(slot);
            }
        }
        // TODO: InputManager.Instance の PlayerJoined / PlayerLeft に登録する。
        //       すでに参加済みのプレイヤー（シーン切り替え後など）がいたら、その分もここで SpawnPlayer する。
    }

    void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.PlayerJoined -= OnPlayerJoined;
            InputManager.Instance.PlayerLeft -= OnPlayerLeft;
        }

        // シーン終了時などにカメラの参照を解除
        foreach (var player in players.Values)
        {
            if (player != null && topDownCamera != null)
            {
                topDownCamera.RemoveTarget(player.transform);
            }
        }

        players.Clear();
        // TODO: OnEnable で登録したイベントを解除する（InputManager.Instance が null のときに注意）。
    }

    void OnPlayerJoined(PlayerInputSlot slot)
    {
        SpawnPlayer(slot);
        // TODO: SpawnPlayer(slot) を呼ぶ。
    }

    void OnPlayerLeft(PlayerInputSlot slot)
    {
        DespawnPlayer(slot.Index);
        // TODO: DespawnPlayer(slot.Index) を呼ぶ。
    }

    /// <summary>
    /// プレイヤーを生成して初期化する。すでにその番号のプレイヤーがいたら何もしない。
    /// 戻り値は生成したプレイヤー（失敗したら null）。
    /// </summary>
    public PlayerController SpawnPlayer(PlayerInputSlot slot)
    {
        if (slot == null || !slot.IsJoined)
            return null;

        if (players.ContainsKey(slot.Index))
            return players[slot.Index];

        if (playerPrefab == null)
        {
            Debug.LogError("[PlayerSpawner] PlayerPrefab が設定されていません。");
            return null;
        }

        Transform spawnPoint = GetSpawnPoint(slot.Index);

        PlayerController player = Instantiate(
            playerPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        player.Initialize(slot);

        players.Add(slot.Index, player);

        if (topDownCamera != null)
        {
            topDownCamera.AddTarget(player.transform);
            topDownCamera.SnapToTargets();
        }

        Debug.Log($"[PlayerSpawner] {slot.Number}P を生成しました。");

        return player;
        // TODO: 1. GetSpawnPoint(slot.Index) の位置・向きで playerPrefab を Instantiate
        //       2. player.Initialize(slot)
        //       3. players に登録
        //       4. topDownCamera.AddTarget(player.transform)
    }

    /// <summary>プレイヤーを消す。カメラの対象からも外す。</summary>
    public void DespawnPlayer(int playerIndex)
    {
        if (!players.TryGetValue(playerIndex, out PlayerController player))
            return;

        players.Remove(playerIndex);

        if (player != null)
        {
            if (topDownCamera != null)
            {
                topDownCamera.RemoveTarget(player.transform);
            }

            Destroy(player.gameObject);
        }

        if (topDownCamera != null)
        {
            topDownCamera.SnapToTargets();
        }

        Debug.Log($"[PlayerSpawner] {playerIndex + 1}P を削除しました。");
        // TODO: players から取り出し、topDownCamera.RemoveTarget してから Destroy する。
    }

    /// <summary>
    /// プレイヤー番号に対応するスポーン地点を返す。足りないときは警告を出して自分の位置を返す。
    /// </summary>
    Transform GetSpawnPoint(int playerIndex)
    {
        if (spawnPoints != null &&
            playerIndex >= 0 &&
            playerIndex < spawnPoints.Length &&
            spawnPoints[playerIndex] != null)
        {
            return spawnPoints[playerIndex];
        }

        Debug.LogWarning(
            $"[PlayerSpawner] {playerIndex + 1}P のスポーン地点がありません。"
        );

        // TODO: spawnPoints[playerIndex] を返す。範囲外なら Debug.LogWarning して transform を返す。
        return transform;
    }

    /// <summary>プレイヤーをスポーン地点に戻す（やり直し・落下時など用）。</summary>
    public void RespawnPlayer(int playerIndex)
    {
        if (!players.TryGetValue(playerIndex, out PlayerController player))
            return;

        if (player == null)
            return;

        Transform spawnPoint = GetSpawnPoint(playerIndex);

        CharacterController controller =
            player.GetComponent<CharacterController>();

        // CharacterControllerを一時的に無効化して位置を変更
        if (controller != null)
        {
            controller.enabled = false;
        }

        player.transform.SetPositionAndRotation(
            spawnPoint.position,
            spawnPoint.rotation
        );

        if (controller != null)
        {
            controller.enabled = true;
        }

        PlayerMovement movement = player.GetComponent<PlayerMovement>();

        if (movement != null)
        {
            movement.Stop();
        }

        if (topDownCamera != null)
        {
            topDownCamera.SnapToTargets();
        }

        Debug.Log($"[PlayerSpawner] {playerIndex + 1}P をリスポーンしました。");
        // TODO: players[playerIndex] を GetSpawnPoint の位置・向きに戻す。
        //       CharacterController を使っている場合は、一度 enabled = false にしてから位置を変えること。
    }
}
