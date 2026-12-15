using System.Collections.Generic;
using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

/// <summary>
/// ステージの一覧（遊ぶ順）。Create → LINKED ROOMS → Stage Database で1つだけ作り、GameManager に設定する。
/// </summary>
[CreateAssetMenu(menuName = "LINKED ROOMS/Stage Database", fileName = "StageDatabase")]
public class StageDatabase : ScriptableObject
{
    [Tooltip("遊ぶ順に並べる")]
    [SerializeField] List<StageData> stages = new List<StageData>();

    public IReadOnlyList<StageData> Stages => stages;

    /// <summary>ステージの数。</summary>
    public int Count => stages.Count;

    /// <summary>番号（0 から）でステージを取得する。範囲外なら null。</summary>
    public StageData GetStage(int index)
    {
        // TODO: 範囲内なら stages[index]、範囲外なら null。
        return null;
    }

    /// <summary>そのステージが何番目か。見つからなければ -1。</summary>
    public int IndexOf(StageData stage)
    {
        // TODO: stages.IndexOf(stage)。
        return -1;
    }

    /// <summary>次のステージ。最後のステージ（または一覧にない）なら null。</summary>
    public StageData GetNextStage(StageData current)
    {
        // TODO: IndexOf(current) + 1 で GetStage。
        return null;
    }

    /// <summary>ID でステージを探す。見つからなければ null。</summary>
    public StageData FindById(string stageId)
    {
        // TODO: stages から StageId が一致するものを返す。
        return null;
    }
}
