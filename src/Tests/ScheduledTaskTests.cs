[NotInParallel]
public class ScheduledTaskTests
{
    // Never call the handler on a task that exists: an elevated test run would disable it

    [Test]
    public void NonExistingTask() =>
        Program.HandleDisableScheduledTask(
            new(
                @"\Microsoft\Windows\Application Experience",
                "WinDebloatDoesNotExist"));

    [Test]
    public void NonExistingFolder() =>
        Program.HandleDisableScheduledTask(
            new(
                @"\WinDebloatDoesNotExist",
                "WinDebloatDoesNotExist"));
}
