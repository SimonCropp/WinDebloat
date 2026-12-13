public record DisableScheduledTaskJob(
    // The task folder, without a trailing backslash. e.g. \Microsoft\Windows\Application Experience
    string Path,
    string Name,
    string? Notes = null) :
    IJob;
