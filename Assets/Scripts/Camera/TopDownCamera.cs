using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 見下ろしカメラ。Main Camera に付ける。
/// 2人のプレイヤー（左右の部屋）が両方とも画面に入るように、位置と高さを自動で調整する。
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

    [Header("Orthographic のときだけ使う")]
    [Tooltip("一番寄ったときの Orthographic Size（画面の縦の半分の長さ、m）")]
    [SerializeField] float minOrthographicSize = 5f;
    [Tooltip("一番引いたときの Orthographic Size（画面の縦の半分の長さ、m）")]
    [SerializeField] float maxOrthographicSize = 12.5f;

    [Header("追従")]
    [Tooltip("目標位置に追いつくまでのおおよその時間（秒）。0 で即座に追従")]
    [SerializeField] float smoothTime = 0.3f;
    [Tooltip("プレイヤーがいないときに映す場所（部屋の中心など）")]
    [SerializeField] Transform defaultFocus;

    /// <summary>映す対象（プレイヤー）。</summary>
    readonly List<Transform> targets = new List<Transform>();
    Camera cam;
    Vector3 velocity;
    float orthographicSizeVelocity;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    /// <summary>映す対象を追加する（PlayerSpawner から呼ばれる）。同じものは二重に追加しない。</summary>
    public void AddTarget(Transform target)
    {
        if (target == null || targets.Contains(target)) return;
        targets.Add(target);
    }

    /// <summary>映す対象から外す（PlayerSpawner から呼ばれる）。</summary>
    public void RemoveTarget(Transform target)
    {
        if (target == null) return;
        targets.Remove(target);
    }

    void LateUpdate()
    {
        // 1. targets から Destroy 済み（null）のものを取り除く
        targets.RemoveAll(t => t == null);

        // 2. 注視点と距離を出す
        Vector3 focusPoint = CalculateFocusPoint();
        float distance = CalculateDistance();

        // 3. 注視点から angle の方向（手前上空）へ distance 離れた位置を目標にする
        Quaternion rot = Quaternion.Euler(angle, 0f, 0f);
        Vector3 desiredPosition = focusPoint - (rot * Vector3.forward) * distance;

        // SmoothDamp で滑らかに移動（smoothTime が 0 以下なら即座に移動）
        if (smoothTime > 0f)
        {
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
        }
        else
        {
            transform.position = desiredPosition;
        }

        // 4. 注視点の方を向く（angle が 90度の真上でも回転が暴れないよう rot をそのまま適用）
        transform.rotation = rot;
    }

    /// <summary>
    /// カメラが見る中心。全員を囲む範囲（Bounds）の中心を返す。
    /// 誰もいなければ defaultFocus（それも無ければ自分の前方）を返す。
    /// </summary>
    Vector3 CalculateFocusPoint()
    {
        if (targets.Count == 0)
        {
            if (defaultFocus != null) return defaultFocus.position;
            return transform.position + transform.forward * minDistance;
        }

        return GetTargetBounds().center;
    }

    /// <summary>
    /// 全員が画面に入る距離を返す（minDistance〜maxDistance に収める）。
    /// 2人が離れるほど遠くなる。
    /// Orthographic のときは距離で映る大きさが変わらないので、距離は maxDistance で固定し、
    /// 代わりに orthographicSize を変えてズームする。
    /// snap が true なら、ズームを補間せずに即座に合わせる。
    /// </summary>
    float CalculateDistance(bool snap = false)
    {
        if (cam.orthographic)
        {
            // 人数が 0〜1 人のときも毎回更新する（2P が抜けたらズームが戻るように）
            float targetSize = CalculateOrthographicSize();
            cam.orthographicSize = snap || smoothTime <= 0f
                ? targetSize
                : Mathf.SmoothDamp(cam.orthographicSize, targetSize, ref orthographicSizeVelocity, smoothTime);
            if (snap) orthographicSizeVelocity = 0f;

            // 人数が変わってもカメラの位置が前後に飛ばないよう、距離は常に同じ
            return maxDistance;
        }

        if (targets.Count <= 1) return minDistance;

        // Perspective の場合：視野角（FOV）から必要なカメラ距離を三角関数で計算
        float halfFovRad = cam.fieldOfView * 0.5f * Mathf.Deg2Rad;
        float requiredDistance = (CalculateRequiredVerticalSize() * 0.5f) / Mathf.Tan(halfFovRad);

        return Mathf.Clamp(requiredDistance, minDistance, maxDistance);
    }

    /// <summary>
    /// Orthographic のときの、全員が画面に入る orthographicSize（minOrthographicSize〜maxOrthographicSize）。
    /// </summary>
    float CalculateOrthographicSize()
    {
        if (targets.Count <= 1) return minOrthographicSize;
        return Mathf.Clamp(CalculateRequiredVerticalSize() * 0.5f, minOrthographicSize, maxOrthographicSize);
    }

    /// <summary>
    /// 全員を映すのに必要な、画面の縦方向の大きさ（m）。余白込み。
    /// </summary>
    float CalculateRequiredVerticalSize()
    {
        Bounds bounds = GetTargetBounds();

        // 上下・左右の必要サイズに余白（padding * 2）を足す
        float width = bounds.size.x + padding * 2f;
        float depth = bounds.size.z + padding * 2f;

        // 斜め（angle）から見下ろす場合、奥行き(Z)が画面の縦方向に投影される長さを補正
        float radAngle = angle * Mathf.Deg2Rad;
        float projectedHeight = depth * Mathf.Sin(radAngle);

        // 画面の縦横比（aspect）を考慮して、縦と横のどちらを基準にすべきか判定
        return Mathf.Max(projectedHeight, width / cam.aspect);
    }

    /// <summary>全対象を囲む範囲を返す。</summary>
    Bounds GetTargetBounds()
    {
        if (targets.Count == 0)
        {
            return new Bounds(transform.position, Vector3.zero);
        }

        Bounds bounds = new Bounds(targets[0].position, Vector3.zero);
        for (int i = 1; i < targets.Count; i++)
        {
            bounds.Encapsulate(targets[i].position);
        }
        return bounds;
    }

    /// <summary>今の対象に合わせて、補間なしで即座に位置を合わせる（シーン開始時・リスポーン時用）。</summary>
    public void SnapToTargets()
    {
        targets.RemoveAll(t => t == null);

        Vector3 focusPoint = CalculateFocusPoint();
        float distance = CalculateDistance(snap: true);

        Quaternion rot = Quaternion.Euler(angle, 0f, 0f);
        transform.position = focusPoint - (rot * Vector3.forward) * distance;
        transform.rotation = rot;
        velocity = Vector3.zero;
    }
}
