using System;
using System.Collections.Generic;
using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0067, CS0169, CS0414, CS0649

/// <summary>
/// 出口。プレイヤーが中に入ったことを StageManager に知らせる。
/// 各部屋の出口に置く（1P の部屋と 2P の部屋に1つずつ）。
/// Collider を付けて Is Trigger にすること。プレイヤー側には Rigidbody か CharacterController が必要。
/// </summary>
[RequireComponent(typeof(Collider))]
public class ExitZone : MonoBehaviour
{
    [Tooltip("この出口を使えるプレイヤー（0 = 1P, 1 = 2P）。-1 なら誰でも可")]
    [SerializeField] int playerIndex = -1;

    /// <summary>中にいるプレイヤーの番号。</summary>
    readonly HashSet<int> playersInside = new HashSet<int>();

    /// <summary>この出口を使えるプレイヤー（-1 = 誰でも）。</summary>
    public int PlayerIndex => playerIndex;

    /// <summary>使えるプレイヤーが1人以上中にいるか。</summary>
    public bool IsOccupied => playersInside.Count > 0;

    /// <summary>プレイヤーが入った。引数はプレイヤー番号。</summary>
    public event Action<int> PlayerEntered;
    /// <summary>プレイヤーが出た。引数はプレイヤー番号。</summary>
    public event Action<int> PlayerExited;

    void OnTriggerEnter(Collider other)
    {
        // TODO: TryGetPlayerIndex で番号を取り、Accepts なら playersInside に追加して PlayerEntered。
    }

    void OnTriggerExit(Collider other)
    {
        // TODO: playersInside から外して PlayerExited。
    }

    /// <summary>そのプレイヤーがこの出口を使えるか。</summary>
    public bool Accepts(int index)
    {
        // TODO: playerIndex が -1 か、index と一致すれば true。
        return false;
    }

    /// <summary>Collider がプレイヤーなら、その番号を返す。</summary>
    bool TryGetPlayerIndex(Collider other, out int index)
    {
        // TODO: other.GetComponentInParent<PlayerController>() があれば index = PlayerIndex で true。
        index = -1;
        return false;
    }

    /// <summary>中にいる記録を消す（ステージのやり直し用）。</summary>
    public void Clear()
    {
        // TODO: playersInside.Clear()。
    }
}
