// The sandbox limits from configuration (appsettings.json or environment variables).
namespace UKSWeb;

/// <summary>How much each visitor may add, how long an unused sandbox lives, and local persistence options.</summary>
public sealed record SandboxSettings(
    int ThoughtLimit,
    double IdleMinutes,
    bool SingleInstance = false,
    string? PersistenceFile = null,
    double AutoSaveSeconds = 0)
{
    public bool HasIdleTimeout => !SingleInstance && IdleMinutes > 0;
    public double EffectiveIdleMinutes => HasIdleTimeout ? IdleMinutes : 0;
    public TimeSpan IdleTimeout => HasIdleTimeout ? TimeSpan.FromMinutes(IdleMinutes) : Timeout.InfiniteTimeSpan;
    public bool HasAutoSave => SingleInstance && PersistenceFile is not null && AutoSaveSeconds > 0;
    public TimeSpan AutoSaveInterval => TimeSpan.FromSeconds(AutoSaveSeconds);
    public string? PersistenceFileName => PersistenceFile is null ? null : Path.GetFileName(PersistenceFile);

    /// <summary>Reads sandbox and persistence settings from configuration.</summary>
    /// <exception cref="InvalidOperationException">A value is out of range.</exception>
    public static SandboxSettings From(IConfiguration configuration)
    {
        var thoughtLimit = configuration.GetValue<int>("ThoughtLimitPerUser", 1000);
        if (thoughtLimit < 1) throw new InvalidOperationException("ThoughtLimitPerUser must be a positive integer.");
        var idleMinutes = configuration.GetValue<double>("SandboxIdleMinutes", 30);
        if (!double.IsFinite(idleMinutes) || idleMinutes < 0 || idleMinutes > TimeSpan.MaxValue.TotalMinutes)
            throw new InvalidOperationException("SandboxIdleMinutes must be a non-negative, finite duration.");
        var singleInstance = configuration.GetValue<bool>("SingleInstance", false);
        var persistenceFile = configuration.GetValue<string?>("PersistenceFile");
        if (string.IsNullOrWhiteSpace(persistenceFile)) persistenceFile = null;
        var autoSaveSeconds = configuration.GetValue<double>("AutoSaveSeconds", 0);
        if (!double.IsFinite(autoSaveSeconds) || autoSaveSeconds < 0 ||
            (autoSaveSeconds > 0 && autoSaveSeconds < 5) || autoSaveSeconds > TimeSpan.MaxValue.TotalSeconds)
            throw new InvalidOperationException("AutoSaveSeconds must be 0 (off) or at least 5 seconds.");
        return new SandboxSettings(thoughtLimit, idleMinutes, singleInstance, persistenceFile, autoSaveSeconds);
    }
}