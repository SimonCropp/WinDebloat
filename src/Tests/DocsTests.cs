public class DocsTests
{
    [Test]
    public void Full()
    {
        var md = ProjectFiles.SolutionDirectory + "actions.include.md";
        File.Delete(md);

        using var writer = File.CreateText(md);

        writer.WriteLine(
            """
            ## Items DeBloated

            """);

        foreach (var group in Program.Groups)
        {
            var id = group
                .Name.ToLower()
                .Replace(' ', '-');
            if (group.IsDefault)
            {
                writer.WriteLine($" * [{group.Name}](#{id})");
            }
            else
            {
                writer.WriteLine($" * [{group.Name}](#{id}) (optional)");
            }
        }

        writer.WriteLine(
            """


            ## Default Items Removed / Disabled


            """);

        foreach (var group in Program.Groups.Where(_ => _.IsDefault))
        {
            WriteGroup(writer, group);
        }

        writer.WriteLine(
            """
            ## Optional Items Removed / Disabled


            """);
        foreach (var group in Program.Groups.Where(_ => !_.IsDefault))
        {
            WriteGroup(writer, group);
        }
    }

    static void WriteGroup(StreamWriter writer, Group group)
    {
        writer.WriteLine(
            $"""
             ### {group.Name}

             """);
        if (group.IsDefault)
        {
            writer.WriteLine(
                $"""
                 Id to exclude: `{group.Id}`

                 """);
        }
        else
        {
            writer.WriteLine(
                $"""
                 Id to include: `{group.Id}`

                 """);
        }

        if (group.Jobs.Count == 1)
        {
            HandleJob(group.Jobs[0], writer, "####");
            return;
        }

        foreach (var job in group.Jobs)
        {
            writer.WriteLine(
                $"""
                 #### {job.Name}

                 """);
            HandleJob(job, writer, "#####");
        }

        writer.WriteLine();
    }

    static void HandleJob(IJob job, TextWriter writer, string headingLevel)
    {
        string command;
        switch (job)
        {
            case DisableServiceJob disableServiceJob:
                writer.WriteLine(
                    $"""
                     {headingLevel} Command to manually apply:

                     ```ps
                     Stop-Service -Name "{disableServiceJob.Name}"
                     Set-Service -Name "{disableServiceJob.Name}"`
                                 -StartupType "Disabled"
                     ```

                     {headingLevel} Command to manually revert:

                     ```ps
                     Set-Service -Name "{disableServiceJob.Name}"`
                                 -StartupType "Automatic"
                     Start-Service -Name "{disableServiceJob.Name}"
                     ```

                     """);
                break;
            case DisableScheduledTaskJob disableScheduledTaskJob:
                writer.WriteLine(
                    $"""
                     Disables the scheduled task `{disableScheduledTaskJob.Path}\{disableScheduledTaskJob.Name}`.

                     {headingLevel} Command to manually apply:

                     ```ps
                     Disable-ScheduledTask -TaskPath "{disableScheduledTaskJob.Path}\"`
                                           -TaskName "{disableScheduledTaskJob.Name}"
                     ```

                     {headingLevel} Command to manually revert:

                     ```ps
                     Enable-ScheduledTask -TaskPath "{disableScheduledTaskJob.Path}\"`
                                          -TaskName "{disableScheduledTaskJob.Name}"
                     ```

                     """);
                break;
            case RegistryValueJob registryJob:
                writer.WriteLine(
                    $"""
                     {headingLevel} Command to manually apply:

                     ```ps
                     Set-ItemProperty -Path "Registry::{registryJob.ShortKey}"`
                                      -Name "{registryJob.KeyName}"`
                                      -Type "{registryJob.Kind}"`
                                      -Value "{registryJob.ApplyValue}"
                     ```

                     {headingLevel} Command to manually revert:

                     """);
                if (registryJob.RevertValue is null)
                {
                    writer.WriteLine(
                        $"""
                         ```ps
                         Remove-ItemProperty -Path "Registry::{registryJob.ShortKey}"`
                                             -Name "{registryJob.KeyName}"
                         ```

                         """);
                }
                else
                {
                    writer.WriteLine(
                        $"""
                         ```ps
                         Set-ItemProperty -Path "Registry::{registryJob.ShortKey}"`
                                          -Name "{registryJob.KeyName}"`
                                          -Type "{registryJob.Kind}"`
                                          -Value "{registryJob.RevertValue}"
                         ```

                         """);
                }

                break;
            case DeleteRegistryValueJob deleteRegistryValueJob:
                writer.WriteLine(
                    $"""
                     {headingLevel} Command to manually apply:

                     ```ps
                     Remove-ItemProperty -Path "Registry::{deleteRegistryValueJob.ShortKey}"`
                                         -Name "{deleteRegistryValueJob.KeyName}"
                     ```

                     """);
                break;
            case DeleteRegistryValuesByPrefixJob deleteRegistryValuesByPrefixJob:
                writer.WriteLine(
                    $$"""
                     {{headingLevel}} Command to manually apply:

                     ```ps
                     $key = Get-Item -Path "Registry::{{deleteRegistryValuesByPrefixJob.ShortKey}}"
                     $key.GetValueNames() |
                         Where-Object { $_ -like "{{deleteRegistryValuesByPrefixJob.Prefix}}*" } |
                         ForEach-Object { Remove-ItemProperty -Path $key.PSPath -Name $_ }
                     ```

                     """);
                break;
            case RegistryKeyJob registryJob:
            {
                if (registryJob.Invert)
                {
                    writer.WriteLine(
                        $"""
                         {headingLevel} Command to manually apply:

                         ```ps
                         Remove-Item -Path "Registry::{registryJob.ShortKey}"
                         ```

                         {headingLevel} Command to manually revert:

                         ```ps
                         New-Item -Path "Registry::{registryJob.ShortKey}" -Value ""
                         ````

                         """);
                }
                else
                {
                    writer.WriteLine(
                        $"""
                         {headingLevel} Command to manually apply:

                         ```ps
                         New-Item -Path "Registry::{registryJob.ShortKey}" -Value ""
                         ````

                         {headingLevel} Command to manually revert:

                         ```ps
                         Remove-Item -Path "Registry::{registryJob.ShortKey}"
                         ```

                         """);
                }
            }
                break;
            case InstallByNameJob installJob:
                writer.WriteLine(
                    $"""
                     Installs `{installJob.Name}` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

                     {headingLevel} Command to manually apply:

                     ```ps
                     winget install --name "{installJob.Name}" --exact
                     ```

                     """);
                break;
            case InstallByIdJob installByIdJob:
                writer.WriteLine(
                    $"""
                     Installs `{installByIdJob.Name}` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

                     {headingLevel} Command to manually apply:

                     ```ps
                     winget install --id "{installByIdJob.Name}" --exact
                     ```

                     """);
                break;
            case UninstallByNameJob uninstallJob:

                command = $"""winget uninstall --name "{uninstallJob.Name}" --exact --all-versions""";

                writer.WriteLine(
                    $"""
                     Uninstalls `{uninstallJob.Name}` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

                     {headingLevel} Command to manually apply:

                     ```ps
                     {command}
                     ```

                     """);
                break;
            case UninstallByIdJob uninstallByIdJob:

                command = $"""winget uninstall --id "{uninstallByIdJob.Name}" --all-versions --exact""";

                writer.WriteLine(
                    $"""
                     Uninstalls `{uninstallByIdJob.Name}` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

                     {headingLevel} Command to manually apply:

                     ```ps
                     {command}
                     ```

                     """);
                break;
            case DeleteDirectoryJob deleteDirectoryJob:

                var psPath = Regex.Replace(deleteDirectoryJob.Path, "%(\\w+)%", "$$env:$1");

                writer.WriteLine(
                    $"""
                     Deletes the directory `{deleteDirectoryJob.Path}`.

                     {headingLevel} Command to manually apply:

                     ```ps
                     Remove-Item -Path "{psPath}" -Recurse -Force
                     ```

                     """);
                break;
            case EnvironmentVariableJob environmentVariableJob:

                writer.WriteLine(
                    $"""
                      Sets environment variable `{environmentVariableJob.Key}` to `{environmentVariableJob.Value}`.

                      {headingLevel} Command to manually apply:

                      ```ps
                      $env:{environmentVariableJob.Key} = "{environmentVariableJob.Value}";
                      ```

                      """);
                break;
        }

        if (job.Notes != null)
        {
            writer.WriteLine(
                $"""
                 {headingLevel} Notes:

                 {job.Notes}

                 """);
        }

        writer.WriteLine();
    }
}