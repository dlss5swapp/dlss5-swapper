namespace DlssSwapperCli;

public sealed record SwapJob(string GameDir, string TargetDll, string Preset);

public static class BulkManifest
{
    public static IReadOnlyList<SwapJob> FilterSupported(IEnumerable<SwapJob> jobs) =>
        jobs.Where(j => Directory.Exists(j.GameDir) && j.TargetDll.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)).ToList();
}
