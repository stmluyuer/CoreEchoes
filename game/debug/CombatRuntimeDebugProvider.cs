using System;
using EarthcoreEchoes.Game.Combat;

/// <summary>
/// 运行时控制台只读诊断来源。
/// Provider 只暴露快照读取能力，不提供任何会改变 Runtime 或 Core 状态的方法。
/// </summary>
public interface IRuntimeDebugProvider
{
    /// <summary>
    /// 诊断来源名称，用于控制台 status 输出和日志定位。
    /// </summary>
    string ProviderName { get; }

    /// <summary>
    /// 尝试读取当前战斗 / Run 快照。
    /// </summary>
    /// <param name="snapshot">读取成功时返回只读快照。</param>
    /// <param name="reason">读取失败时返回面向开发者的简短原因。</param>
    /// <returns>读取成功返回 true。</returns>
    bool TryGetSnapshot(out CombatSnapshot snapshot, out string reason);
}

/// <summary>
/// CombatRuntime / RunFlowRuntime 的只读诊断适配器。
/// </summary>
public sealed class CombatRuntimeDebugProvider : IRuntimeDebugProvider
{
    private readonly Func<CombatSnapshot> _snapshotFactory;

    public CombatRuntimeDebugProvider(string providerName, CombatRuntime runtime)
    {
        ProviderName = string.IsNullOrWhiteSpace(providerName) ? "CombatRuntime" : providerName;
        _snapshotFactory = runtime is null
            ? throw new ArgumentNullException(nameof(runtime))
            : runtime.GetSnapshot;
    }

    public CombatRuntimeDebugProvider(string providerName, RunFlowRuntime runtime)
    {
        ProviderName = string.IsNullOrWhiteSpace(providerName) ? "RunFlowRuntime" : providerName;
        _snapshotFactory = runtime is null
            ? throw new ArgumentNullException(nameof(runtime))
            : runtime.GetSnapshot;
    }

    public string ProviderName { get; }

    public bool TryGetSnapshot(out CombatSnapshot snapshot, out string reason)
    {
        try
        {
            snapshot = _snapshotFactory();
            reason = string.Empty;
            return true;
        }
        catch (Exception exception)
        {
            snapshot = null;
            reason = exception.Message;
            return false;
        }
    }
}
