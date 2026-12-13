// Wraps the Task Scheduler COM API
// https://learn.microsoft.com/en-us/windows/win32/taskschd/task-scheduler-objects
static class ScheduledTasks
{
    // HRESULT_FROM_WIN32(ERROR_FILE_NOT_FOUND)
    const int fileNotFound = unchecked((int) 0x80070002);

    // HRESULT_FROM_WIN32(ERROR_PATH_NOT_FOUND)
    const int pathNotFound = unchecked((int) 0x80070003);

    // E_ACCESSDENIED
    public const int AccessDenied = unchecked((int) 0x80070005);

    // TASK_STATE_RUNNING
    public const int Running = 4;

    // Returns the IRegisteredTask, or null when the folder or the task does not exist
    public static dynamic? Find(string path, string name)
    {
        var type = Type.GetTypeFromProgID("Schedule.Service", throwOnError: true)!;
        dynamic service = Activator.CreateInstance(type)!;
        service.Connect();
        try
        {
            return service.GetFolder(path).GetTask(name);
        }
        catch (Exception exception) when (exception.HResult is fileNotFound or pathNotFound)
        {
            return null;
        }
    }
}
