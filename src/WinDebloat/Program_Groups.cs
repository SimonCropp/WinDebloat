public static partial class Program
{
    public static List<Group> Groups =
    [
        new(
            "3D Viewer",
            true,
            new UninstallByNameJob(
                "3D Viewer",
                Notes: " * [AppStore: 3D Viewer](https://apps.microsoft.com/store/detail/3d-viewer/9NBLGGH42THS)")),
        new(
            "Advertiser Id",
            true,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo",
                "Enabled",
                0,
                1,
                "AdvertisingInfo",
                Notes: " * [General privacy settings in Windows](https://support.microsoft.com/en-us/windows/general-privacy-settings-in-windows-7c7f6a09-cebd-5589-c376-7f505e5bf65a)")),
        new(
            "Bing Desktop Visual Search",
            true,
            [
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                    "ShowVisualSearchDesktopIcon",
                    0,
                    1,
                    "ShowVisualSearchDesktopIcon",
                    Notes:  """
                            * Disables the Bing "Visual search to find similar images" on the desktop <br><img src="/src/VisualSearchToFindSimilarImages.png"/>
                            * Prevents launching a browser with Bing search when the desktop is clicked
                            * [Learn Microsoft - How to turn off or move the new Visual Search desktop icon](https://learn.microsoft.com/en-us/answers/questions/5575751/how-to-turn-off-or-move-the-new-visual-search-desk)
                            """)
            ]),
        new(
            "Bing Wallpaper Context Menu",
            true,
            [
                new RegistryKeyJob(
                    RegistryHive.CurrentUser,
                    @"Software\Classes\DesktopBackground\Shell\.SpotlightLearnMore",
                    Notes:
                    """
                    * Removes "Explore background" or "Learn about this background" from desktop right-click context menu
                    * This context menu item opens Microsoft Bing's spotlight page
                    * [Eleven Forum: Remove Explore Background](https://www.elevenforum.com/t/add-or-remove-learn-about-this-background-desktop-context-menu-in-windows-11.40663/)
                    """),
                new RegistryKeyJob(
                    RegistryHive.CurrentUser,
                    @"Software\Classes\DesktopBackground\Shell\.SpotlightNextImage",
                    Notes:
                    """
                    * Removes "Next desktop background" or "Next background" from desktop right-click context menu
                    * This context menu item allows switching between Bing daily images
                    * [Eleven Forum: Remove Next Background](https://www.elevenforum.com/t/add-or-remove-next-desktop-background-desktop-context-menu-in-windows-11.40665/)
                    """)
            ]),
        new(
            "Camera",
            true,
            new UninstallByNameJob(
                "Windows Camera",
                Notes: " * [AppStore: Windows Camera](https://apps.microsoft.com/store/detail/windows-camera/9WZDNCRFJBBG)")),
        new(
            "Chat",
            true,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "TaskbarMn",
                0,
                1,
                "TaskbarMn",
                Notes: " * [Managing the Teams Chat icon on Windows 11](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/managing-teams-chat-icon-windows-11)")),
        new(
            "Clock",
            false,
            [
                new UninstallByNameJob(
                    "Windows Clock",
                    Notes: " * [AppStore: Windows Clock](https://apps.microsoft.com/store/detail/windows-clock/9WZDNCRFJ3PR)"),
                new UninstallByNameJob("Windows Alarms & Clock"),
            ]),
        new(
            "Clipchamp",
            true,
            new UninstallByNameJob(
                "Clipchamp",
                Notes: " * [AppStore: Clipchamp](https://apps.microsoft.com/store/detail/microsoft-clipchamp/9P1J8S7CCWWT)")),
        new("Cortana", true, new UninstallByNameJob("Cortana")),
        new(
            "Copilot",
            false,
            [
                new UninstallByNameJob("Microsoft Copilot"),
                new UninstallByNameJob("Microsoft 365 Copilot"),
                new UninstallByNameJob("Microsoft 365 (Office)"),
                new UninstallByNameJob("Copilot"),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked",
                    "{CB3B0003-8088-4EDE-8769-8B354AB2FF8C}",
                    "",
                    null,
                    "Explorer: Ask Copilot (HKLM)",
                    RegistryValueKind.String,
                    Notes: " * Remove 'Ask Copilot' from Right-Click Menu in File Explorer."),
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked",
                    "{CB3B0003-8088-4EDE-8769-8B354AB2FF8C}",
                    "",
                    null,
                    "Explorer: Ask Copilot (HKCU)",
                    RegistryValueKind.String,
                    Notes: " * Remove 'Ask Copilot' from Right-Click Menu in File Explorer (per-user hive — required on recent Windows 11 builds). Restart Explorer to take effect."),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\WindowsNotepad",
                    "DisableAIFeatures",
                    1,
                    0,
                    "Copilot Notepad"),
            ]),
        new(
            "Consumer Features",
            false,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\CloudContent",
                "DisableWindowsConsumerFeatures",
                1,
                0,
                "DisableWindowsConsumerFeatures",
                Notes:
                """
                * Stops Windows silently installing promoted and suggested apps (e.g. Candy Crush, TikTok)
                * Fully effective on Pro/Enterprise/Education editions; the effect on Home is limited in recent builds
                * [admx.help: DisableWindowsConsumerFeatures](https://admx.help/?Category=Windows_10_2016&Policy=Microsoft.Policies.CloudContent::DisableWindowsConsumerFeatures)
                """)),
        new(
            "Customize This Folder",
            false,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer",
                "NoCustomizeThisFolder",
                1,
                0,
                "NoCustomizeThisFolder",
                Notes:
                """
                * Removes Explorer "Customize this folder" functionality. Both from the context menu and from the properties tab.
                """)),
        new(
            "Default Browser Prompt",
            false,
            [
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Policies\Google\Chrome",
                    "DefaultBrowserSettingEnabled",
                    0,
                    1,
                    "Chrome DefaultBrowserSettingEnabled",
                    Notes:
                    """
                    * Disables the prompt to set chrome as the default browser
                    * Use [Change Default Apps in Windows](https://support.microsoft.com/en-au/windows/change-default-apps-in-windows-e5d82cad-17d1-c53b-3505-f10a32e1894d) to manually control the default browser
                    """),
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Policies\Microsoft\Edge",
                    "DefaultBrowserSettingEnabled",
                    0,
                    1,
                    "Edge DefaultBrowserSettingEnabled",
                    Notes:
                    """
                    * Disables the prompt to set edge as the default browser
                    * Use [Change Default Apps in Windows](https://support.microsoft.com/en-au/windows/change-default-apps-in-windows-e5d82cad-17d1-c53b-3505-f10a32e1894d) to manually control the default browser
                    """),
            ]),
        new(
            "DevHome",
            false,
            new UninstallByIdJob(
                "Microsoft.DevHome",
                Notes: " * [Dev Home](https://learn.microsoft.com/en-us/windows/dev-home/)")),
        new(
            "dotnet",
            false,
            [
                new EnvironmentVariableJob(
                    "dotnetTelemetry",
                    "DOTNET_CLI_TELEMETRY_OPTOUT",
                    "true",
                    Notes: " * [Opt out of .NET SDK and .NET CLI telemetry](https://learn.microsoft.com/en-us/dotnet/core/tools/telemetry#how-to-opt-out)"),
                new EnvironmentVariableJob(
                    "dotnetWorkloadUpdateNotify",
                    "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE",
                    "true",
                    Notes: " * Disables the .NET SDK background check for workload updates, which leaves `dotnet-sdk-advertising-temp` directories in `%TEMP%`. Use `dotnet workload update` to update workloads manually"),
            ]),
        new(
            "Developer Mode",
            false,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\Appx",
                "AllowDevelopmentWithoutDevLicense",
                1,
                0,
                "AllowDevelopmentWithoutDevLicense",
                Notes: " * [Developer Mode features and debugging](https://learn.microsoft.com/en-us/windows/apps/get-started/developer-mode-features-and-debugging)")),
        new(
            "Edge Auto Launch",
            true,
            new DeleteRegistryValuesByPrefixJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Run",
                "MicrosoftEdgeAutoLaunch_",
                "MicrosoftEdgeAutoLaunch",
                Notes:
                """
                * Removes the `MicrosoftEdgeAutoLaunch_*` Run entry that Edge adds to launch itself (`msedge.exe --win-session-start`) at sign-in
                * Edge can recreate this entry, for example after an update, so it is removed on every run
                """)),
        new(
            "Edge Background Mode",
            true,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Edge",
                "BackgroundModeEnabled",
                0,
                1,
                "BackgroundModeEnabled",
                Notes:
                """
                * [Continue running background apps after Microsoft Edge closes](https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies#backgroundmodeenabled)
                * Prevents Edge processes starting on sign-in and staying resident after Edge is closed
                """)),
        new(
            "Edge Bing SideBar",
            false,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Edge",
                "HubsSidebarEnabled",
                0,
                1,
                "HubsSidebarEnabled",
                Notes:
                """
                * [Microsoft Edge now has a Bing AI chatbot sidebar](https://www.theverge.com/2023/3/14/23639375/microsoft-edge-bing-ai-sidebar-chatbot-feature)
                * Disables the Edge Bing Sidebar <br><img src="/src/edgeBingIcon.png" height="200px">
                """)),
        new(
            "Edge Desktop Search Bar",
            true,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Edge",
                "WebWidgetAllowed",
                0,
                1,
                "WebWidgetAllowed",
                Notes: " * [Enable the Search bar ](https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies#webwidgetallowed)")),
        new(
            "Edge Default Location To Blank",
            false,
            [
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"SOFTWARE\Policies\Microsoft\Edge",
                    "HomepageLocation",
                    "about:blank",
                    null,
                    "HomepageLocation",
                    RegistryValueKind.String,
                    Notes: " * [Set home page to blank](https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies#homepagelocation)"),
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"SOFTWARE\Policies\Microsoft\Edge",
                    "NewTabPageLocation",
                    "about:blank",
                    null,
                    "NewTabPageLocation",
                    RegistryValueKind.String,
                    Notes: " * [Set new tab to blank](https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies#newtabpagelocation)")
            ]),
        new(
            "EdgeRecommendations",
            true,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Edge",
                "ShowRecommendationsEnabled",
                0,
                1,
                "ShowRecommendationsEnabled",
                Notes:
                """
                * [Allow feature recommendations and browser assistance notifications from Microsoft Edge](https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies#showrecommendationsenabled)
                * Disables "Switch default search engine Microsoft Bing in Chrome" <br><img src="/src/SwitchToBingInChrome.png" height="200px">
                """)),
        new(
            "Error Reporting",
            false,
            new DisableScheduledTaskJob(
                @"\Microsoft\Windows\Windows Error Reporting",
                "QueueReporting",
                Notes:
                """
                * Runs `wermgr.exe -upload`, which processes queued Windows Error Reporting reports and uploads crash reports to Microsoft
                * Optional since crash reports help Microsoft find and fix the cause of crashes
                """)),
        new(
            "Explorer 3D Objects",
            true,
            new RegistryKeyJob(
                RegistryHive.LocalMachine,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\MyComputer\NameSpace\{0DB7E03F-FC29-4DC6-9020-FF41B59E513A}",
                Invert: true)
        ),
        new(
            "Explorer Classic Menu",
            false,
            new RegistryKeyJob(
                RegistryHive.CurrentUser,
                @"Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32")),
        new(
            "Feedback Hub",
            true,
            new UninstallByNameJob("Feedback Hub")),
        new(
            "FileExtensions",
            true,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "HideFileExt",
                0,
                1,
                "HideFileExt")),
        new(
            "FilmsAndTV",
            true,
            new UninstallByNameJob("Films & TV")),
        new(
            "Games",
            true,
            [
                new UninstallByNameJob("Solitaire & Casual Games"),
                new UninstallByNameJob("Microsoft Solitaire Collection")
            ]),
        new("Game Assist", false, new UninstallByNameJob("Microsoft Edge Game Assist")),
        new("Get Help", true, new UninstallByNameJob("Get Help")),
        new(
            "Give Access To",
            false,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked",
                "{f81e9010-6ea4-11ce-a7ff-00aa003ca9f6}",
                "",
                null,
                "Block `Give Access To`",
                RegistryValueKind.String,
                Notes:
                """
                * Removes Explorer "Give access to" functionality. Both from the context menu and from the properties tab.
                """)),
        new(
            "Health Check", false,
            new UninstallByNameJob(
                "Windows PC Health Check",
                Notes: " * [How to use the PC Health Check app](https://support.microsoft.com/en-us/windows/how-to-use-the-pc-health-check-app-9c8abd9b-03ba-4e67-81ef-36f37caa7844)")),
        new(
            "HP Vendorware",
            "HP",
            false,
            [
                new UninstallByNameJob("HP Desktop Support Utilities"),
                new UninstallByNameJob("HP Documentation"),
                new UninstallByNameJob("HP Notifications"),
                new UninstallByNameJob("HPHelp"),
                new DisableServiceJob("HpTouchpointAnalyticsService"),
                new DisableServiceJob("HPAppHelperCap"),
                new DisableServiceJob("HPDiagsCap"),
                new DisableServiceJob("HPSysInfoCap"),
                new DisableServiceJob("hpsvcsscan"),
                new DisableServiceJob("HotKeyServiceDSU")
            ]),
        new("Internet Connection Sharing", true, new UninstallByNameJob("SharedAccess")),
        new(
            "Lock Screen Ads",
            true,
            [
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                    "RotatingLockScreenOverlayEnabled",
                    0,
                    1,
                    "RotatingLockScreenOverlayEnabled",
                    Notes: " * [Configure Windows Spotlight on the lock screen](https://learn.microsoft.com/en-us/windows/configuration/windows-spotlight)"),
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                    "SubscribedContent-338387Enabled",
                    0,
                    1,
                    "SubscribedContent"),
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                    "SubscribedContent-338389Enabled",
                    0,
                    1,
                    "SubscribedContent-338389Enabled"),
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                    "SubscribedContent-353696Enabled",
                    0,
                    1,
                    "SubscribedContent-353696Enabled"),
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                    "SubscribedContent-353698Enabled",
                    0,
                    1,
                    "SubscribedContent-353698Enabled"),
            ]),
        new(
            "Learn about this image",
            true,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\HideDesktopIcons\NewStartPanel",
                "{2cc5ca98-6485-489a-920e-b3e88a6ccce3}",
                1,
                null,
                "NewStartPanel",
                Notes:
                """
                * Removes "Learn about this image" from the desktop <br><img src="/src/LearnAboutThisImage.png" height="200px">
                * [How to Remove the ‘Learn More About this Picture’ Icon in Windows 11](https://www.digitbin.com/remove-learn-about-this-picture-icon-windows-11/).
                """)),
        new("Mail and Calendar", true, new UninstallByNameJob("Mail and Calendar")),
        new(
            "Maps",
            true,
            [
                new UninstallByNameJob("Windows Maps"),
                new DisableServiceJob("MapsBroker"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Maps",
                    "MapsToastTask",
                    Notes: " * Shows Maps related notifications"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Maps",
                    "MapsUpdateTask",
                    Notes: " * Checks for updates to maps downloaded for offline use")
            ]),
        new("Media Player", true, new UninstallByNameJob("Windows Media Player")),
        new("Mixed Reality Portal", true, new UninstallByNameJob("Mixed Reality Portal")),
        new("Movies and TV", true, new UninstallByNameJob("Movies & TV")),
        new(
            "News",
            true,
            [
                new UninstallByNameJob("Microsoft News"),
                new UninstallByNameJob("News")
            ]),
        new("OneNote", true, new UninstallByNameJob("OneNote for Windows 10")),
        new("Office 365", false, new UninstallByNameJob("Microsoft 365 (Office)")),
        new(
            "Office Cloud Files",
            false,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer",
                "ShowCloudFilesInQuickAccess",
                0,
                1,
                "ShowCloudFilesInQuickAccess",
                Notes:
                """
                * Disables Office cloud files in explorer<br>
                  <img src="/src/OfficeExplorer.png" height="200px"><br>
                  <img src="/src/OfficeExplorerDialog.png" height="150px"><br>
                  <img src="/src/OfficeExplorerOptions.png" height="300px">
                """)),
        new(
            "OneDrive",
            false,
            new UninstallByIdJob(
                "Microsoft.OneDrive",
                Notes: " * [OneDrive Personal Cloud Storage](https://www.microsoft.com/en-au/microsoft-365/onedrive/online-cloud-storage)")
        ),
        new("Pay", true, new UninstallByNameJob("Microsoft Pay")),
        new("People", true, new UninstallByNameJob("Microsoft People")),
        new(
            "Phone Link",
            false,
            new UninstallByNameJob(
                "Phone Link",
                Notes: " * [AppStore: Phone Link](https://apps.microsoft.com/store/detail/phone-link/9NMPJ99VJBWV)")),
        new("Photos", true, new UninstallByNameJob("Microsoft Photos")),
        new("Power Automate", true, new UninstallByNameJob("Power Automate")),
        new(
            "PowerShell Unrestricted",
            true,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Microsoft\PowerShell\1\ShellIds\Microsoft.PowerShell",
                "ExecutionPolicy",
                "Unrestricted",
                "Restricted",
                "ExecutionPolicy",
                RegistryValueKind.String)),
        new("Printer", false, new DisableServiceJob("Spooler")),
        new("Print 3D", true, new UninstallByNameJob("Print 3D")),
        new(
            "Program Compatibility Assistant",
            false,
            new DisableServiceJob("PcaSvc")),
        new(
            "Quick Assist",
            false,
            new UninstallByNameJob(
                "Quick Assist",
                Notes: " * [Solve PC problems over a remote connection](https://support.microsoft.com/en-us/windows/solve-pc-problems-over-a-remote-connection-b077e31a-16f4-2529-1a47-21f6a9040bf3)")),
        new(
            "Recall",
            false,
            [
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\WindowsAI",
                    "DisableAIDataAnalysis",
                    1,
                    0,
                    "DisableAIDataAnalysis",
                    Notes:
                    """
                    * Stops Windows saving screen snapshots for Recall (AI screen capture and analysis)
                    * Requires Windows 11 24H2 or later. Note the policy key is `WindowsAI`, not `WindowsCopilot`
                    * [Policy CSP - WindowsAI / DisableAIDataAnalysis](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai#disableaidataanalysis)
                    """),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\WindowsAI",
                    "DisableClickToDo",
                    1,
                    0,
                    "DisableClickToDo",
                    Notes:
                    """
                    * Disables Click to Do (screenshots the screen and analyzes it to suggest actions) and removes its entry points
                    * [Policy CSP - WindowsAI / DisableClickToDo](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai#disableclicktodo)
                    """),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\WindowsAI",
                    "AllowRecallEnablement",
                    0,
                    1,
                    "AllowRecallEnablement",
                    Notes:
                    """
                    * Disables the Recall optional component and removes the Recall bits from the device
                    * Any previously saved snapshots are deleted
                    * Requires a restart to take effect
                    * Requires Windows 11 24H2 or later
                    * [Policy CSP - WindowsAI / AllowRecallEnablement](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai#allowrecallenablement)
                    """)
            ]),
        new(
            "Restart Apps",
            true,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows NT\CurrentVersion\Winlogon",
                "RestartApps",
                0,
                1,
                "RestartApps",
                Notes: " * Disables 'Automatically save my restartable apps and restart them when I sign back in', which reopens apps such as Edge after a reboot")),
        new(
            "Skype",
            true,
            new UninstallByNameJob(
                "Skype",
                Notes: " * [AppStore: Skype](https://apps.microsoft.com/store/detail/skype/9WZDNCRFJ364)")),
        new(
            "Spotify",
            true,
            new UninstallByNameJob("Spotify Music")),
        new(
            "Startup boost",
            true,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Edge",
                "StartupBoostEnabled",
                0,
                1,
                "StartupBoostEnabled",
                Notes: " * [Microsoft Edge Startup boost](https://www.microsoft.com/en-us/edge/features/startup-boost)")
        ),
        new(
            "Start Menu Recommendations",
            true,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Windows\Explorer",
                "HideRecommendedSection",
                1,
                0,
                "HideRecommendedSection",
                Notes:
                """
                 * The parent path `HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Explorer` may need to be created if it doesn;t exist
                 * [Policy CSP - Start / hiderecommendedsection](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-start#hiderecommendedsection)
                """)),
        new(
            "Sticky Notes",
            true,
            new UninstallByNameJob(
                "Microsoft Sticky Notes",
                Notes: " * [AppStore: Sticky Notes](https://apps.microsoft.com/store/detail/microsoft-sticky-notes/9NBLGGH4QGHW)")),
        new(
            "Store Notifications",
            false,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Notifications\Settings\Microsoft.WindowsStore_8wekyb3d8bbwe!App",
                "Enabled",
                0,
                1,
                "Microsoft Store Notifications",
                Notes:
                """
                * Disables toast notifications from the Microsoft Store, such as the "PC Game Pass is included" promotional popup offering a free 3 months of Game Pass <br><img src="/src/StoreNotifications.png" height="200px">
                * Equivalent to Settings > Notifications > Microsoft Store > Off
                """)),
        new(
            "TaskBar Search",
            true,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Search",
                "SearchboxTaskbarMode",
                0,
                1,
                "SearchboxTaskbarMode")),
        new(
            "Task View",
            true,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "ShowTaskViewButton",
                0,
                1,
                "ShowTaskViewButton")),
        new(
            "Teams",
            false,
            [
                new UninstallByIdJob(
                    "Microsoft.Teams.Classic",
                    Notes: " * [Microsoft Teams](https://www.microsoft.com/en-au/microsoft-teams/group-chat-software)"),
                new UninstallByIdJob("Microsoft.Teams.Free"),
                new UninstallByIdJob("Microsoft.Teams")
            ]),
        new(
            "Teams Installer",
            true,
            new UninstallByNameJob(
                "Teams Machine-Wide Installer",
                Notes: " * [Bulk install Teams using Windows Installer](https://learn.microsoft.com/en-us/microsoftteams/msi-deployment)")),
        new(
            "Telemetry",
            true,
            [
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\DataCollection",
                    "AllowTelemetry",
                    0,
                    1,
                    "Allow Telemetry"),
                new DeleteRegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\DataCollection",
                    "Allow Telemetry",
                    "Legacy Allow Telemetry value",
                    Notes:
                    """
                    * Removes the stale `Allow Telemetry` value (note the space) written by WinDebloat 0.3.0 to 1.14.0
                    * Windows only reads `AllowTelemetry`, so the stale value never had any effect and is safe to remove
                    """),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\System",
                    "EnableActivityFeed",
                    0,
                    1,
                    "EnableActivityFeed",
                    Notes:
                    """
                    * Disables the Activity Feed (Timeline)
                    * [Policy CSP - Privacy](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy)
                    """),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\System",
                    "PublishUserActivities",
                    0,
                    1,
                    "PublishUserActivities",
                    Notes:
                    """
                    * Stops Windows publishing user activities to the Activity Feed
                    * [Policy CSP - Privacy](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy)
                    """),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\System",
                    "UploadUserActivities",
                    0,
                    1,
                    "UploadUserActivities",
                    Notes:
                    """
                    * Stops Windows uploading user activities to the cloud
                    * [Policy CSP - Privacy](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy)
                    """),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\DataCollection",
                    "DoNotShowFeedbackNotifications",
                    1,
                    0,
                    "DoNotShowFeedbackNotifications",
                    Notes:
                    """
                    * Stops Windows prompting for feedback
                    * [Manage connections from Windows to Microsoft services - Feedback & diagnostics](https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services#1816-feedback--diagnostics)
                    """),
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                    "Start_TrackProgs",
                    0,
                    1,
                    "Start_TrackProgs",
                    Notes: " * Stops tracking app launches used for `Most used` in the Start menu and search"),
                new DisableServiceJob("DiagTrack"),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\AppCompat",
                    "AITEnable",
                    0,
                    1,
                    "AITEnable",
                    Notes:
                    """
                    * Turns off the Application Telemetry engine, which tracks how applications use Windows components
                    * Group policy: `Computer Configuration` > `Administrative Templates` > `Windows Components` > `Application Compatibility` > `Turn off Application Telemetry`
                    * [Policy CSP - ADMX_AppCompat](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-appcompat#appcompatturnoffapplicationimpacttelemetry)
                    """),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\AppCompat",
                    "DisableInventory",
                    1,
                    0,
                    "DisableInventory",
                    Notes:
                    """
                    * Turns off the Inventory Collector, which inventories applications, files, devices, and drivers and sends the information to Microsoft
                    * Group policy: `Computer Configuration` > `Administrative Templates` > `Windows Components` > `Application Compatibility` > `Turn off Inventory Collector`
                    * [Policy CSP - ADMX_AppCompat](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-appcompat#appcompatturnoffprograminventory)
                    """),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Application Experience",
                    "Microsoft Compatibility Appraiser",
                    Notes:
                    """
                    * Runs `CompatTelRunner.exe` (shown as `Microsoft Compatibility Telemetry` in Task Manager) to collect compatibility telemetry
                    * Exists on older builds of Windows. Skipped when the task does not exist
                    """),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Application Experience",
                    "Microsoft Compatibility Appraiser Exp",
                    Notes: " * Runs `CompatTelRunner.exe` (shown as `Microsoft Compatibility Telemetry` in Task Manager) to collect compatibility telemetry"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Application Experience",
                    "MareBackup",
                    Notes: " * Runs `CompatTelRunner.exe` (shown as `Microsoft Compatibility Telemetry` in Task Manager) to update the software inventory, run the compatibility appraiser, and back up compatibility data"),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\SQMClient\Windows",
                    "CEIPEnable",
                    0,
                    1,
                    "CEIPEnable",
                    Notes:
                    """
                    * Opts all users out of the Windows Customer Experience Improvement Program (CEIP), which collects hardware configuration and usage data
                    * The CEIP scheduled tasks below, the Application Telemetry engine, and the Inventory Collector do nothing when CEIP is off
                    * Group policy: `Computer Configuration` > `Administrative Templates` > `System` > `Internet Communication Management` > `Internet Communication settings` > `Turn off Windows Customer Experience Improvement Program`
                    """),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Customer Experience Improvement Program",
                    "Consolidator",
                    Notes: " * Runs `wsqmcons.exe`, which collects and sends CEIP usage data to Microsoft"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Customer Experience Improvement Program",
                    "UsbCeip",
                    Notes: " * Collects USB statistics and sends them to Microsoft as part of CEIP"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Autochk",
                    "Proxy",
                    Notes: " * Collects and uploads autochk (disk check) usage data as part of CEIP"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\DiskDiagnostic",
                    "Microsoft-Windows-DiskDiagnosticDataCollector",
                    Notes: " * Reports disk and system information to Microsoft as part of CEIP"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Device Information",
                    "Device",
                    Notes: " * Runs `devicecensus.exe`, which collects device information for Windows diagnostic data"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Device Information",
                    "Device User",
                    Notes: " * Runs `devicecensus.exe` for the signed in user, which collects device information for Windows diagnostic data"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Feedback\Siuf",
                    "DmClient",
                    Notes: " * Runs `dmclient.exe`, which downloads the questions used by Windows feedback prompts (System Initiated User Feedback)"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Feedback\Siuf",
                    "DmClientOnScenarioDownload",
                    Notes: " * Runs `dmclient.exe`, which downloads the questions used by Windows feedback prompts (System Initiated User Feedback)"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\Windows\Sustainability",
                    "SustainabilityTelemetry",
                    Notes: " * Sends sustainability telemetry events")
            ]),
        new(
            "Text and Image Generation",
            false,
            [
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\Windows\AppPrivacy",
                    "LetAppsAccessSystemAIModels",
                    2,
                    0,
                    "LetAppsAccessSystemAIModels",
                    Notes:
                    """
                    * Force denies apps use of the on-device generative AI models (`Settings` > `Privacy & security` > `Text and image generation`) <br><img src="/src/TextAndImageGeneration.png" height="200px">
                    * Policy values: `0` = user in control, `1` = force allow, `2` = force deny
                    * Group policy: `Computer Configuration` > `Administrative Templates` > `Windows Components` > `App Privacy` > `Let Windows apps make use of Text and image generation features of Windows`
                    """),
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\systemAIModels",
                    "Value",
                    "Deny",
                    "Allow",
                    "Text and image generation (HKLM)",
                    RegistryValueKind.String,
                    Notes: " * Turns off the device wide `Text and image generation` toggle"),
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\systemAIModels",
                    "Value",
                    "Deny",
                    "Allow",
                    "Text and image generation (HKCU)",
                    RegistryValueKind.String,
                    Notes: " * Turns off `Let apps use Text and image generation` for the current user"),
            ]),
        new(
            "Tips",
            true,
            new UninstallByNameJob("Microsoft Tips")),
        new("To Do",
            true,
            new UninstallByNameJob(
                "Microsoft To Do",
                Notes: " * [AppStore: To Do](https://apps.microsoft.com/store/detail/microsoft-to-do-lists-tasks-reminders/9NBLGGH5R558)")),
        new(
            "Visual Studio Telemetry",
            false,
            [
                new RegistryValueJob(
                    RegistryHive.LocalMachine,
                    @"SOFTWARE\Policies\Microsoft\VisualStudio\SQM",
                    "OptIn",
                    0,
                    1,
                    "OptIn",
                    Notes:
                    """
                    * Opts out of the Visual Studio Customer Experience Improvement Program (VSCEIP), which is the source of the Visual Studio telemetry data
                    * [Visual Studio Customer Experience Improvement Program](https://learn.microsoft.com/en-us/visualstudio/ide/visual-studio-experience-improvement-program)
                    """),
                new DeleteDirectoryJob(
                    @"%LocalAppData%\Temp\VSTelem",
                    "VSTelem",
                    Notes: " * Deletes the cached VSCEIP telemetry data"),
                new DeleteDirectoryJob(
                    @"%LocalAppData%\Temp\VSTelem.Out",
                    "VSTelem.Out",
                    Notes: " * Deletes the cached VSCEIP telemetry output data"),
            ]),
        new("Voice Recorder", false, new UninstallByNameJob("Windows Voice Recorder")),
        new("Weather", true, new UninstallByNameJob("MSN Weather")),
        new("Web Experience Pack", true, new UninstallByNameJob("Windows Web Experience Pack")),
        new(
            "Start Menu Store Search",
            true,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\SearchSettings",
                "IsStoreSuggestionsEnabled",
                0,
                1,
                "IsStoreSuggestionsEnabled",
                Notes:
                """
                * Removes the "Store" section (suggested Microsoft Store apps and games) from Start menu / Windows Search results <br><img src="/src/StartMenuStoreSearch.png" height="200px">
                * Equivalent to Settings > Privacy & security > Search > Show suggested search results > Microsoft Store > Off
                """)),
        new(
            "Start Menu Web Search",
            true,
            new RegistryValueJob(
                RegistryHive.CurrentUser,
                @"SOFTWARE\Policies\Microsoft\Windows\Explorer",
                "DisableSearchBoxSuggestions",
                1,
                0,
                "DisableSearchBoxSuggestions")),
        new(
            "Welcome Experience",
            true,
            [
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                    "SubscribedContent-310093Enabled",
                    0,
                    1,
                    "SubscribedContent-310093Enabled",
                    Notes: " * Turns off `Show me the Windows welcome experience after updates and when signed in to show what's new and suggested`"),
                new RegistryValueJob(
                    RegistryHive.CurrentUser,
                    @"Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement",
                    "ScoobeSystemSettingEnabled",
                    0,
                    1,
                    "ScoobeSystemSettingEnabled",
                    Notes: " * Turns off `Suggest ways to get the most out of Windows and finish setting up this device`. Stops the post-update \"Get Started\" screen that promotes apps such as WhatsApp, Spotify, LinkedIn, TikTok, Duolingo, and Netflix"),
            ]),
        new("Whiteboard", true, new UninstallByNameJob("Microsoft Whiteboard")),
        new(
            "Widgets",
            true,
            new RegistryValueJob(
                RegistryHive.LocalMachine,
                @"SOFTWARE\Policies\Microsoft\Dsh",
                "AllowNewsAndInterests",
                0,
                null,
                "AllowNewsAndInterests",
                Notes:
                """
                * [Disable Widgets via policy](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-newsandinterests#allownewsandinterests). The `TaskbarDa` value is protected by the User Choice Protection Driver on recent Windows 11 builds and cannot be written.
                * Recent versions of the User Choice Protection Driver (UCPD.sys) also block writes to `AllowNewsAndInterests`, even for administrators. See [kolbi.cz: UCPD.sys part 2](https://kolbi.cz/blog/2025/07/15/ucpd-sys-userchoice-protection-driver-part-2/) and [Winhance: Show Widgets fails because UCPD blocks AllowNewsAndInterests](https://github.com/memstechtips/Winhance/issues/780).
                * When the write is blocked, the value is applied through local Group Policy instead. This is the same as setting `Computer Configuration > Administrative Templates > Windows Components > Widgets > Allow widgets` to `Disabled` in gpedit. To revert, set that policy back to `Not Configured`.
                """)),
        new(
            "Xbox",
            true,
            [
                new UninstallByNameJob("Xbox TCUI"),
                new UninstallByNameJob("Xbox Console Companion"),
                new UninstallByNameJob("Xbox Game Bar Plugin"),
                new UninstallByNameJob("Xbox Identity Provider"),
                new UninstallByNameJob("Xbox Game Speech Window"),
                new UninstallByNameJob("Xbox Game Bar"),
                new UninstallByNameJob("Xbox Accessories"),
                new UninstallByNameJob("Xbox"),
                new DisableScheduledTaskJob(
                    @"\Microsoft\XblGameSave",
                    "XblGameSaveTask",
                    Notes: " * Syncs Xbox game saves. Not needed once the Xbox apps are removed"),
            ]),
    ];
}