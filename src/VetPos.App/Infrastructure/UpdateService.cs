using System.IO;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using Velopack;
using Velopack.Sources;
using VetPos.Core.Domain;
using VetPos.Core.Rules;
using VetPos.Core.Settings;
using VetPos.Data.Services;

namespace VetPos.App.Infrastructure;

public enum UpdateState
{
    None,
    Downloading,
    Ready,
    Failed,
}

/// <summary>
/// Keeps the shop on the newest version quietly in the background. After login, checks 10 seconds
/// later (and then every 2 hours when the till is idle), downloads and verifies in the background,
/// and shows a calm top-bar message after login: "Update ready. Restart when you finish work."
/// Failures are written to the log and never shown to the cashier.
/// </summary>
public sealed partial class UpdateService(SettingsService settings, BackupService backups, ILogger<UpdateService> logger) : ObservableObject
{
    private UpdateManager? _manager;
    private UpdateInfo? _pending;
    private DispatcherTimer? _timer;
    private long _nextAutomaticCheck;
    private bool _automaticOperation;
    private bool _interruptedByActivity;
    private bool _signedIn;
    private Func<bool>? _canRunInBackground;
    private CancellationTokenSource? _operation;
    private Task<UpdateInfo?>? _feedCheck;
    private string? _feedSource;
    private bool _backedUpForExit;

    [ObservableProperty] private UpdateState _state = UpdateState.None;
    [ObservableProperty] private bool _isRestarting;
    [ObservableProperty] private bool _isWorking;
    [ObservableProperty] private bool _isIndeterminate;
    [ObservableProperty] private int _progress;
    [ObservableProperty] private string _status = "Updates are checked automatically in the background.";

    /// <summary>The downloaded version waiting for a restart, e.g. "1.0.3"; null when none.</summary>
    [ObservableProperty] private string? _readyVersion;

    /// <summary>Hidden by "Later" until the next version.</summary>
    [ObservableProperty] private bool _dismissed;

    public bool NeedsExitBackup => _pending is not null && !IsRestarting && !_backedUpForExit;
    public string CurrentVersion { get; } = App.Version;

    private void Cancel() => _operation?.Cancel();

    public static UpdateManager CreateManager(string? source)
    {
        var where = string.IsNullOrWhiteSpace(source) ? UpdateSettings.DefaultSource : source.Trim();
        IUpdateSource src = where.Contains("github.com/", StringComparison.OrdinalIgnoreCase)
            ? new GithubSource(where.TrimEnd('/'), null, false)
            : where.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                ? new SimpleWebSource(where)
                : new SimpleFileSource(new DirectoryInfo(where));
        return new UpdateManager(src);
    }

    public void Start(Func<bool> canRunInBackground)
    {
        _canRunInBackground = canRunInBackground;
        if (_timer is not null) return;
        ScheduleAutomaticCheck(TimeSpan.FromHours(2));
        _timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromSeconds(5) };
        _timer.Tick += async (_, _) =>
        {
            if (!_signedIn || _canRunInBackground is null) return;
            if (!_canRunInBackground())
            {
                if (_automaticOperation && !_interruptedByActivity && _operation is { IsCancellationRequested: false })
                {
                    _interruptedByActivity = true;
                    ScheduleAutomaticCheck(TimeSpan.FromMinutes(5));
                    Cancel();
                }
                return;
            }

            if (IsWorking || IsRestarting || ReadyVersion is not null || Environment.TickCount64 < _nextAutomaticCheck) return;

            ScheduleAutomaticCheck(TimeSpan.FromHours(2));
            await ErrorHandling.Quietly(async () =>
            {
                var s = await Task.Run(() => settings.GetAsync<UpdateSettings>(UpdateSettings.Key));
                if (s.CheckOnStart && _canRunInBackground()) await CheckAsync(quiet: true);
                else if (s.CheckOnStart) ScheduleAutomaticCheck(TimeSpan.FromMinutes(2));
            }, "update check");
        };
        _timer.Start();
    }

    /// <summary>Schedules the first background update check 10 seconds after login.</summary>
    public void NotifySignedIn()
    {
        _signedIn = true;
        if (ReadyVersion is null && !IsWorking)
            ScheduleAutomaticCheck(TimeSpan.FromSeconds(10));
    }

    public void NotifySignedOut() => _signedIn = false;

    private void ScheduleAutomaticCheck(TimeSpan delay) =>
        _nextAutomaticCheck = Environment.TickCount64 + (long)delay.TotalMilliseconds;

    public async Task CheckAsync(bool quiet)
    {
        if (IsRestarting) return;
        if (IsWorking)
        {
            if (!quiet && !_interruptedByActivity) _automaticOperation = false;
            return;
        }
        _automaticOperation = quiet;
        _interruptedByActivity = false;
        using var operation = new CancellationTokenSource();
        _operation = operation;
        IsWorking = IsIndeterminate = true;
        Progress = 0;
        if (!quiet) Status = "Checking for updates…";
        try
        {
            var source = (await Task.Run(() => settings.GetAsync<UpdateSettings>(UpdateSettings.Key, operation.Token), operation.Token)).Source;
            var manager = await Task.Run(() => CreateManager(source), operation.Token);
            if (!manager.IsInstalled)
            {
                if (!quiet) Status = "Updates are available in the installed copy of VetPOS.";
                State = ReadyVersion is null ? UpdateState.None : UpdateState.Ready;
                return;
            }

            if (_feedCheck is null || _feedCheck.IsCompleted || _feedSource != source)
            {
                _feedSource = source;
                _feedCheck = Task.Run(async () => await manager.CheckForUpdatesAsync());
                _ = _feedCheck.ContinueWith(task =>
                    logger.LogDebug(task.Exception, "Update feed request failed"),
                    CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
            }
            var update = await _feedCheck.WaitAsync(TimeSpan.FromSeconds(25), operation.Token);
            operation.Token.ThrowIfCancellationRequested();
            if (update is null)
            {
                State = ReadyVersion is null ? UpdateState.None : UpdateState.Ready;
                if (!quiet)
                    Status = ReadyVersion is not null ? "Update ready. Restart when you finish work." : $"VetPOS {CurrentVersion} is up to date.";
                return;
            }

            var version = update.TargetFullRelease.Version.ToString();
            var previousVersion = ReadyVersion;
            if (version != previousVersion)
            {
                State = UpdateState.Downloading;
                if (!quiet) Status = $"Downloading VetPOS {version}…";
                using var download = CancellationTokenSource.CreateLinkedTokenSource(operation.Token);
                download.CancelAfter(TimeSpan.FromMinutes(3));
                var dispatcher = System.Windows.Application.Current?.Dispatcher;
                await Task.Run(() => manager.DownloadUpdatesAsync(update, percent =>
                {
                    if (percent <= 0 || dispatcher is null) return;
                    download.CancelAfter(TimeSpan.FromMinutes(3));
                    _ = dispatcher.InvokeAsync(() =>
                    {
                        if (_operation != operation || operation.IsCancellationRequested) return;
                        IsIndeterminate = percent >= 100;
                        Progress = Math.Clamp(percent, 0, 100);
                        if (!quiet)
                        {
                            Status = percent >= 100
                                ? $"Verifying VetPOS {version}…"
                                : $"Downloading VetPOS {version} · {Progress}%";
                        }
                    }, DispatcherPriority.Background);
                }, download.Token), download.Token);
                operation.Token.ThrowIfCancellationRequested();
                _manager = manager;
                _pending = update;
                _backedUpForExit = false;
                ReadyVersion = version;
            }
            State = UpdateState.Ready;
            if (!quiet || version != previousVersion) Dismissed = false;
            Status = "Update ready. Restart when you finish work.";
        }
        catch (Exception) when (operation.IsCancellationRequested)
        {
            if (!quiet)
                Status = _interruptedByActivity
                    ? "The update will retry when the till is idle."
                    : "Update cancelled. You can check again any time.";
        }
        catch (Exception ex) when (ex is TimeoutException or OperationCanceledException)
        {
            logger.LogWarning(ex, "Update timed out");
            State = ReadyVersion is null ? UpdateState.Failed : UpdateState.Ready;
            if (!quiet) Status = "The update took too long. Check your connection and try again.";
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Update check or download failed (quiet={Quiet})", quiet);
            State = ReadyVersion is null ? UpdateState.Failed : UpdateState.Ready;
            if (!quiet) Status = "Could not check or download the update. Check your connection and try again.";
        }
        finally
        {
            _operation = null;
            _automaticOperation = false;
            IsWorking = IsIndeterminate = false;
        }
    }

    /// <summary>
    /// Backup, then restart into the new version.
    /// A PreUpdate backup is always made first so the shop's data is never at risk.
    /// </summary>
    public async Task RestartNowAsync(Actor actor)
    {
        if (_manager is null || _pending is null || IsWorking || IsRestarting) return;
        IsRestarting = true;
        try
        {
            Status = "Backing up your data before restart…";
            logger.LogInformation("Pre-update backup started before installing {Version}", _pending.TargetFullRelease.Version);
            var backup = await Task.Run(() => backups.CreateAsync(BackupKind.PreUpdate, actor));
            logger.LogInformation("Pre-update backup complete: {File} — restarting to apply update", backup.FileName);
            Status = "Restarting to install the update…";
            _manager.ApplyUpdatesAndRestart(_pending);
        }
        catch
        {
            IsRestarting = false;
            Status = "Could not restart for the update. You can try again.";
            throw;
        }
    }

    public async Task BackUpOnCloseAsync()
    {
        Cancel();
        Status = "Backing up your data before installing…";
        try
        {
            await Task.Run(() => backups.CreateAsync(BackupKind.PreUpdate, actor: null));
            _backedUpForExit = true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Pre-update backup failed; update will be deferred");
        }
    }

    /// <summary>Apply on exit only after a verified backup.</summary>
    public void ApplyOnExit()
    {
        _timer?.Stop();
        Cancel();
        if (_manager is null || _pending is null || IsRestarting || !_backedUpForExit) return;
        try
        {
            _manager.WaitExitThenApplyUpdates(_pending.TargetFullRelease, silent: true, restart: false);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not schedule the update on exit");
        }
    }
}
