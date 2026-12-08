using System.Collections.Generic;
using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

/// <summary>
/// 見下ろしカメラ。Main Camera に付ける。
/// 2人のプレイヤー（左右の部屋）が両方とも画面に入るように、位置と高さを自動で調整する。
///
/// 決めてよいこと（担当者の判断で）:
///   ・真上から見るか、斜め上から見るか（angle）
///   ・Perspective にするか Orthographic にするか
///   ・常に部屋全体を映すか、プレイヤーに合わせてズームするか
/// </summary>
[RequireComponent(typeof(Camera))]
public class TopDownCamera : MonoBehaviour
{
    [Header("角度・距離")]
    [Tooltip("見下ろす角度（90 = 真上、60 くらいで斜め上から）")]
    [SerializeField, Range(30f, 90f)] float angle = 60f;

    [Tooltip("一番寄ったときのカメラの距離")]
    [SerializeField] float minDistance = 10f;

    [Tooltip("一番引いたときのカメラの距離")]
    [SerializeField] float maxDistance = 25f;

    [Tooltip("画面の端に残す余白（m）。プレイヤーが画面ギリギリにならないように")]
    [SerializeField] float padding = 2f;

    [Header("追従")]
    [Tooltip("目標位置に追いつくまでのおおよその時間（秒）。0 で即座に追従")]
    [SerializeField] float smoothTime = 0.3f;

    [Tooltip("プレイヤーがいないときに映す場所（部屋の中心など）")]
    [SerializeField] Transform defaultFocus;

    /// <summary>映す対象（プレイヤー）。</summary>
    readonly List<Transform> targets = new List<Transform>();

    Camera cam;
    Vector3 velocity;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    /// <summary>映す対象を追加する（PlayerSpawner から呼ばれる）。同じものは二重に追加しない。</summary>
    public void AddTarget(Transform target)
    {
        // TODO: targets に追加する（null と重複は無視）。
    }

    /// <summary>映す対象から外す（PlayerSpawner から呼ばれる）。</summary>
    public void RemoveTarget(Transform target)
    {
        // TODO: targets から外す。
    }

    void LateUpdate()
    {
        // TODO: 1. targets から Destroy 済み（null）のものを取り除く
        //       2. CalculateFocusPoint() で注視点、CalculateDistance() で距離を出す
        //       3. 注視点から angle の方向へ distance 離れた位置を目標にして、SmoothDamp で近づける
        //       4. 注視点の方を向く
        //       ※ プレイヤーの移動が終わってから動かすため LateUpdate で行う
    }

    /// <summary>
    /// カメラが見る中心。全員を囲む範囲（Bounds）の中心を返す。
    /// 誰もいなければ defaultFocus（それも無ければ自分の前方）を返す。
    /// </summary>
    Vector3 CalculateFocusPoint()
    {
        // TODO: GetTargetBounds().center を返す。targets が空なら defaultFocus の位置。
        return Vector3.zero;
    }

    /// <summary>
    /// 全員が画面に入る距離を返す（minDistance〜maxDistance に収める）。
    /// 2人が離れるほど遠くなる。
    /// </summary>
    float CalculateDistance()
    {
        // TODO: GetTargetBounds() の大きさ + padding と、カメラの視野角(cam.fieldOfView)・
        //       画面比(cam.aspect)から必要な距離を計算し、Mathf.Clamp で範囲に収める。
        //       Orthographic にする場合は、距離ではなく cam.orthographicSize を変える。
        return minDistance;
    }

    /// <summary>全対象を囲む範囲を返す。</summary>
    Bounds GetTargetBounds()
    {
        // TODO: 最初の対象の位置で Bounds を作り、残りを Encapsulate する。
        return new Bounds(transform.position, Vector3.zero);
    }

    /// <summary>今の対象に合わせて、補間なしで即座に位置を合わせる（シーン開始時・リスポーン時用）。</summary>
    public void SnapToTargets()
    {
        // TODO: LateUpdate と同じ計算をして、SmoothDamp を使わずに位置と向きを直接設定する。
    }
}
