/// <summary>
/// ステージをクリアしたときの結果。クリア画面の表示や記録の保存に使う。
/// 記録したいもの（リセット回数・銃を撃った回数など）が決まったら、ここに項目を足す。
/// </summary>
public readonly struct StageResult
{
    /// <summary>クリアしたステージ。</summary>
    public readonly StageData Stage;

    /// <summary>クリアまでにかかった時間（秒、ポーズ中は数えない）。</summary>
    public readonly float ClearTime;

    /// <summary>やり直した回数。</summary>
    public readonly int ResetCount;

    public StageResult(StageData stage, float clearTime, int resetCount)
    {
        Stage = stage;
        ClearTime = clearTime;
        ResetCount = resetCount;
    }
}
