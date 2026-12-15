/// <summary>
/// ステージをやり直したとき、元の状態に戻す必要があるものに付けるインターフェース。
/// 例: 動かせる箱 → 最初の位置に戻す / 開いた扉 → 閉じる
/// ギミックを作るときは、これを実装しておけば StageManager.ResetStage() で自動的に戻る。
///
///   public class PushableBox : MonoBehaviour, IResettable
///   {
///       Vector3 startPosition;
///       void Awake() => startPosition = transform.position;
///       public void ResetState() => transform.position = startPosition;
///   }
/// </summary>
public interface IResettable
{
    /// <summary>ステージ開始時の状態に戻す。</summary>
    void ResetState();
}
