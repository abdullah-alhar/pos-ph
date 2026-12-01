using System.IO;
using System.Runtime.InteropServices;
using VetPos.Core.Infrastructure;

namespace VetPos.App.Infrastructure;

/// <summary>
/// Checks the PC can run the till: Windows 10 (1809) or newer, 64-bit, enough free disk space
/// for the database and backups, and whether the PC has low-end hardware (<= 4 GB RAM or <= 2 cores).
/// </summary>
public static class SystemCheck
{
    public const long LowDiskBytes = 500L * 1024 * 1024;
    private const ulong LowRamBytes = 4UL * 1024 * 1024 * 1024 + (256UL * 1024 * 1024); // ~4 GB reported physical RAM

    /// <summary>True on weak PCs (2 cores or less, or 4 GB RAM or less) where Lite mode helps.</summary>
    public static bool IsLowEndHardware()
    {
        if (Environment.ProcessorCount <= 2) return true;
        var totalRam = TotalPhysicalMemoryBytes();
        return totalRam > 0 && totalRam <= LowRamBytes;
    }

    public static ulong TotalPhysicalMemoryBytes()
    {
        if (!OperatingSystem.IsWindows()) return 0;
        var status = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
        return GlobalMemoryStatusEx(ref status) ? status.TotalPhys : 0;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhys;
        public ulong AvailPhys;
        public ulong TotalPageFile;
        public ulong AvailPageFile;
        public ulong TotalVirtual;
        public ulong AvailVirtual;
        public ulong AvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx lpBuffer);

    /// <summary>A reason the app cannot run on this PC, or null.</summary>
    public static string? Blocking()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
            return "VetPOS needs Windows 10 (version 1809 or newer) or Windows 11. Please update Windows.";
        if (!Environment.Is64BitOperatingSystem)
            return "VetPOS needs 64-bit Windows.";
        return null;
    }

    /// <summary>A warning to show after start (low disk space), or null.</summary>
    public static string? Warning(AppPaths paths)
    {
        try
        {
            var drive = new DriveInfo(Path.GetPathRoot(paths.Root)!);
            if (drive.AvailableFreeSpace < LowDiskBytes)
                return $"The disk is almost full ({drive.AvailableFreeSpace / 1024 / 1024} MB free). Backups may fail — free some space.";
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException)
        {
            // Unknown drive (network folder): nothing to warn about.
        }
        return null;
    }
}
