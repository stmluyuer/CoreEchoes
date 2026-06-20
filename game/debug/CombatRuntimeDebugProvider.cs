using System;
using EarthcoreEchoes.Core.Combat;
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
/// RuntimeConsole 的开发期可变调试目标。
/// 只暴露 Runtime 调试专用方法，不让控制台直接接触 Core 状态。
/// </summary>
public interface IRuntimeDebugCommandTarget : IRuntimeDebugProvider
{
    bool HasCheckpoint { get; }

    void SaveCheckpoint();

    CombatRuntimeResult RestoreCheckpoint();

    CombatRuntimeResult SetHeat(int heat);

    CombatRuntimeResult SetPlayerHealth(int health);

    CombatRuntimeResult SetGold(int gold);

    CombatRuntimeResult SetHeartMarks(int marks);

    CombatRuntimeResult SetRestraintEcho(int echo);

    CombatRuntimeResult TouchPKey();

    CombatRuntimeResult CompleteCombat();

    CombatRuntimeResult ResetCombat(int seed);

    CombatRuntimeResult RunNext(int seed);

    CombatRuntimeResult EnterFinale();

    CombatRuntimeResult GenerateReward(int seed);

    CombatRuntimeResult OpenShop(int seed);

    CombatRuntimeResult AddDeckCard(string cardId);

    CombatRuntimeResult KillAllEnemies();
}

/// <summary>
/// CombatRuntime / RunFlowRuntime 的只读诊断适配器。
/// </summary>
public sealed class CombatRuntimeDebugProvider : IRuntimeDebugCommandTarget
{
    private readonly Func<CombatSnapshot> _snapshotFactory;
    private readonly Func<CombatDebugCheckpoint> _saveCheckpoint;
    private readonly Func<CombatDebugCheckpoint, CombatRuntimeResult> _restoreCheckpoint;
    private readonly Func<int, CombatRuntimeResult> _setHeat;
    private readonly Func<int, CombatRuntimeResult> _setPlayerHealth;
    private readonly Func<int, CombatRuntimeResult> _setGold;
    private readonly Func<int, CombatRuntimeResult> _setHeartMarks;
    private readonly Func<int, CombatRuntimeResult> _setRestraintEcho;
    private readonly Func<CombatRuntimeResult> _touchPKey;
    private readonly Func<CombatRuntimeResult> _completeCombat;
    private readonly Func<int, CombatRuntimeResult> _resetCombat;
    private readonly Func<int, CombatRuntimeResult> _runNext;
    private readonly Func<CombatRuntimeResult> _enterFinale;
    private readonly Func<int, CombatRuntimeResult> _generateReward;
    private readonly Func<int, CombatRuntimeResult> _openShop;
    private readonly Func<string, CombatRuntimeResult> _addDeckCard;
    private readonly Func<CombatRuntimeResult> _killAllEnemies;
    private CombatDebugCheckpoint _checkpoint;

    public CombatRuntimeDebugProvider(string providerName, CombatRuntime runtime)
    {
        ProviderName = string.IsNullOrWhiteSpace(providerName) ? "CombatRuntime" : providerName;
        if (runtime is null)
        {
            throw new ArgumentNullException(nameof(runtime));
        }

        _snapshotFactory = runtime.GetSnapshot;
        _saveCheckpoint = runtime.SaveDebugCheckpoint;
        _restoreCheckpoint = runtime.RestoreDebugCheckpoint;
        _setHeat = runtime.DebugSetHeat;
        _setPlayerHealth = runtime.DebugSetPlayerHealth;
        _setGold = runtime.DebugSetGold;
        _setHeartMarks = runtime.DebugSetHeartMarks;
        _setRestraintEcho = runtime.DebugSetRestraintEcho;
        _touchPKey = runtime.RequestCombatPKeyTouch;
        _completeCombat = runtime.DebugCompleteCombat;
        _resetCombat = runtime.StartCurrentRunEncounter;
        _runNext = _ => runtime.ContinueRun();
        _enterFinale = runtime.EnterFinale;
        _generateReward = runtime.GenerateCombatReward;
        _openShop = _ => runtime.BeginShopVisit();
        _addDeckCard = runtime.DebugAddDeckCard;
        _killAllEnemies = runtime.DebugCompleteCombat;
    }

    public CombatRuntimeDebugProvider(string providerName, RunFlowRuntime runtime)
    {
        ProviderName = string.IsNullOrWhiteSpace(providerName) ? "RunFlowRuntime" : providerName;
        if (runtime is null)
        {
            throw new ArgumentNullException(nameof(runtime));
        }

        _snapshotFactory = runtime.GetSnapshot;
        _saveCheckpoint = runtime.SaveDebugCheckpoint;
        _restoreCheckpoint = runtime.RestoreDebugCheckpoint;
        _setHeat = runtime.DebugSetHeat;
        _setPlayerHealth = runtime.DebugSetPlayerHealth;
        _setGold = runtime.DebugSetGold;
        _setHeartMarks = runtime.DebugSetHeartMarks;
        _setRestraintEcho = runtime.DebugSetRestraintEcho;
        _touchPKey = runtime.DebugTouchPKey;
        _completeCombat = runtime.DebugCompleteCombat;
        _resetCombat = runtime.DebugResetCombat;
        _runNext = runtime.DebugRunNext;
        _enterFinale = runtime.DebugEnterFinale;
        _generateReward = runtime.DebugGenerateReward;
        _openShop = runtime.DebugOpenShop;
        _addDeckCard = runtime.DebugAddDeckCard;
        _killAllEnemies = runtime.DebugKillAllEnemies;
    }

    public string ProviderName { get; }

    public bool HasCheckpoint => _checkpoint is not null;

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

    public void SaveCheckpoint()
    {
        _checkpoint = _saveCheckpoint();
    }

    public CombatRuntimeResult RestoreCheckpoint()
    {
        if (_checkpoint is null)
        {
            throw new InvalidOperationException("No debug checkpoint has been saved.");
        }

        return _restoreCheckpoint(_checkpoint);
    }

    public CombatRuntimeResult SetHeat(int heat) => _setHeat(heat);

    public CombatRuntimeResult SetPlayerHealth(int health) => _setPlayerHealth(health);

    public CombatRuntimeResult SetGold(int gold) => _setGold(gold);

    public CombatRuntimeResult SetHeartMarks(int marks) => _setHeartMarks(marks);

    public CombatRuntimeResult SetRestraintEcho(int echo) => _setRestraintEcho(echo);

    public CombatRuntimeResult TouchPKey() => _touchPKey();

    public CombatRuntimeResult CompleteCombat() => _completeCombat();

    public CombatRuntimeResult ResetCombat(int seed) => _resetCombat(seed);

    public CombatRuntimeResult RunNext(int seed) => _runNext(seed);

    public CombatRuntimeResult EnterFinale() => _enterFinale();

    public CombatRuntimeResult GenerateReward(int seed) => _generateReward(seed);

    public CombatRuntimeResult OpenShop(int seed) => _openShop(seed);

    public CombatRuntimeResult AddDeckCard(string cardId) => _addDeckCard(cardId);

    public CombatRuntimeResult KillAllEnemies() => _killAllEnemies();
}
