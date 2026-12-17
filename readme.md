# <img src="/src/icon.png" height="30px" width="30px"> WinDebloat

[![Build status](https://github.com/SimonCropp/WinDebloat/actions/workflows/build.yml/badge.svg)](https://github.com/SimonCropp/WinDebloat/actions/workflows/build.yml)
[![NuGet Status](https://img.shields.io/nuget/v/WinDebloat.svg)](https://www.nuget.org/packages/WinDebloat/)

A dotnet tool that removes the bloat in Windows 11

> [!WARNING]
> This tool makes changes to the Registry. Consider doing a backup before using.

**See [Milestones](../../milestones?state=closed) for release notes.**


## Requirements

 * [dotnet CLI](https://docs.microsoft.com/en-us/dotnet/core/tools/). At least version 8.
 * [WinGet](https://learn.microsoft.com/en-us/windows/package-manager/). At least version 1.5.2201. See [winget-cli/releases](https://github.com/microsoft/winget-cli/releases) to install a specific version.


## Install [WinDebloat](https://nuget.org/packages/WinDebloat/)

```ps
dotnet tool install -g WinDebloat
```


## Usage

```ps
WinDebloat
```

### Including/Excluding items

Ids are case insensitive.

Ids for each item are listed below.


### Including items

Optional items can be included by using the `--include` argument:

```ps
WinDebloat --include Paint
```

See [Optional Items Removed / Disabled](#optional-items-removed--disabled)


#### Including all Optional items

```ps
WinDebloat --include-all
```


### Excluding items

Items can be excluded by using the `--exclude` argument:

```ps
WinDebloat --exclude AdvertiserId Xbox
```


<!-- include: actions. path: /src/actions.include.md -->
## Items DeBloated

 * [3D Viewer](#3d-viewer)
 * [Advertiser Id](#advertiser-id)
 * [Bing Desktop Visual Search](#bing-desktop-visual-search)
 * [Bing Wallpaper Context Menu](#bing-wallpaper-context-menu)
 * [Camera](#camera)
 * [Chat](#chat)
 * [Clock](#clock) (optional)
 * [Clipchamp](#clipchamp)
 * [Cortana](#cortana)
 * [Copilot](#copilot) (optional)
 * [Consumer Features](#consumer-features) (optional)
 * [Customize This Folder](#customize-this-folder) (optional)
 * [Default Browser Prompt](#default-browser-prompt) (optional)
 * [DevHome](#devhome) (optional)
 * [dotnet](#dotnet) (optional)
 * [Developer Mode](#developer-mode) (optional)
 * [Edge Auto Launch](#edge-auto-launch)
 * [Edge Background Mode](#edge-background-mode)
 * [Edge Bing SideBar](#edge-bing-sidebar) (optional)
 * [Edge Desktop Search Bar](#edge-desktop-search-bar)
 * [Edge Default Location To Blank](#edge-default-location-to-blank) (optional)
 * [EdgeRecommendations](#edgerecommendations)
 * [Error Reporting](#error-reporting) (optional)
 * [Explorer 3D Objects](#explorer-3d-objects)
 * [Explorer Classic Menu](#explorer-classic-menu) (optional)
 * [Feedback Hub](#feedback-hub)
 * [FileExtensions](#fileextensions)
 * [FilmsAndTV](#filmsandtv)
 * [Games](#games)
 * [Game Assist](#game-assist) (optional)
 * [Get Help](#get-help)
 * [Give Access To](#give-access-to) (optional)
 * [Health Check](#health-check) (optional)
 * [HP Vendorware](#hp-vendorware) (optional)
 * [Internet Connection Sharing](#internet-connection-sharing)
 * [Lock Screen Ads](#lock-screen-ads)
 * [Learn about this image](#learn-about-this-image)
 * [Mail and Calendar](#mail-and-calendar)
 * [Maps](#maps)
 * [Media Player](#media-player)
 * [Mixed Reality Portal](#mixed-reality-portal)
 * [Movies and TV](#movies-and-tv)
 * [News](#news)
 * [OneNote](#onenote)
 * [Office 365](#office-365) (optional)
 * [Office Cloud Files](#office-cloud-files) (optional)
 * [OneDrive](#onedrive) (optional)
 * [Pay](#pay)
 * [People](#people)
 * [Phone Link](#phone-link) (optional)
 * [Photos](#photos)
 * [Power Automate](#power-automate)
 * [PowerShell Unrestricted](#powershell-unrestricted)
 * [Printer](#printer) (optional)
 * [Print 3D](#print-3d)
 * [Program Compatibility Assistant](#program-compatibility-assistant) (optional)
 * [Quick Assist](#quick-assist) (optional)
 * [Recall](#recall) (optional)
 * [Restart Apps](#restart-apps)
 * [Skype](#skype)
 * [Spotify](#spotify)
 * [Startup boost](#startup-boost)
 * [Start Menu Recommendations](#start-menu-recommendations)
 * [Sticky Notes](#sticky-notes)
 * [Store Notifications](#store-notifications) (optional)
 * [TaskBar Search](#taskbar-search)
 * [Task View](#task-view)
 * [Teams](#teams) (optional)
 * [Teams Installer](#teams-installer)
 * [Telemetry](#telemetry)
 * [Text and Image Generation](#text-and-image-generation) (optional)
 * [Tips](#tips)
 * [To Do](#to-do)
 * [Visual Studio Telemetry](#visual-studio-telemetry) (optional)
 * [Voice Recorder](#voice-recorder) (optional)
 * [Weather](#weather)
 * [Web Experience Pack](#web-experience-pack)
 * [Start Menu Store Search](#start-menu-store-search)
 * [Start Menu Web Search](#start-menu-web-search)
 * [Welcome Experience](#welcome-experience)
 * [Whiteboard](#whiteboard)
 * [Widgets](#widgets)
 * [Xbox](#xbox)


## Default Items Removed / Disabled


### 3D Viewer

Id to exclude: `3DViewer`

Uninstalls `3D Viewer` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "3D Viewer" --exact --all-versions
```

#### Notes:

 * [AppStore: 3D Viewer](https://apps.microsoft.com/store/detail/3d-viewer/9NBLGGH42THS)


### Advertiser Id

Id to exclude: `AdvertiserId`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo"`
                 -Name "Enabled"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo"`
                 -Name "Enabled"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

 * [General privacy settings in Windows](https://support.microsoft.com/en-us/windows/general-privacy-settings-in-windows-7c7f6a09-cebd-5589-c376-7f505e5bf65a)


### Bing Desktop Visual Search

Id to exclude: `BingDesktopVisualSearch`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"`
                 -Name "ShowVisualSearchDesktopIcon"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"`
                 -Name "ShowVisualSearchDesktopIcon"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

* Disables the Bing "Visual search to find similar images" on the desktop <br><img src="/src/VisualSearchToFindSimilarImages.png"/>
* Prevents launching a browser with Bing search when the desktop is clicked
* [Learn Microsoft - How to turn off or move the new Visual Search desktop icon](https://learn.microsoft.com/en-us/answers/questions/5575751/how-to-turn-off-or-move-the-new-visual-search-desk)


### Bing Wallpaper Context Menu

Id to exclude: `BingWallpaperContextMenu`

#### .SpotlightLearnMore

##### Command to manually apply:

```ps
New-Item -Path "Registry::HKCU\Software\Classes\DesktopBackground\Shell\.SpotlightLearnMore" -Value ""
````

##### Command to manually revert:

```ps
Remove-Item -Path "Registry::HKCU\Software\Classes\DesktopBackground\Shell\.SpotlightLearnMore"
```

##### Notes:

* Removes "Explore background" or "Learn about this background" from desktop right-click context menu
* This context menu item opens Microsoft Bing's spotlight page
* [Eleven Forum: Remove Explore Background](https://www.elevenforum.com/t/add-or-remove-learn-about-this-background-desktop-context-menu-in-windows-11.40663/)


#### .SpotlightNextImage

##### Command to manually apply:

```ps
New-Item -Path "Registry::HKCU\Software\Classes\DesktopBackground\Shell\.SpotlightNextImage" -Value ""
````

##### Command to manually revert:

```ps
Remove-Item -Path "Registry::HKCU\Software\Classes\DesktopBackground\Shell\.SpotlightNextImage"
```

##### Notes:

* Removes "Next desktop background" or "Next background" from desktop right-click context menu
* This context menu item allows switching between Bing daily images
* [Eleven Forum: Remove Next Background](https://www.elevenforum.com/t/add-or-remove-next-desktop-background-desktop-context-menu-in-windows-11.40665/)



### Camera

Id to exclude: `Camera`

Uninstalls `Windows Camera` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Windows Camera" --exact --all-versions
```

#### Notes:

 * [AppStore: Windows Camera](https://apps.microsoft.com/store/detail/windows-camera/9WZDNCRFJBBG)


### Chat

Id to exclude: `Chat`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"`
                 -Name "TaskbarMn"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"`
                 -Name "TaskbarMn"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

 * [Managing the Teams Chat icon on Windows 11](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/managing-teams-chat-icon-windows-11)


### Clipchamp

Id to exclude: `Clipchamp`

Uninstalls `Clipchamp` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Clipchamp" --exact --all-versions
```

#### Notes:

 * [AppStore: Clipchamp](https://apps.microsoft.com/store/detail/microsoft-clipchamp/9P1J8S7CCWWT)


### Cortana

Id to exclude: `Cortana`

Uninstalls `Cortana` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Cortana" --exact --all-versions
```


### Edge Auto Launch

Id to exclude: `EdgeAutoLaunch`

#### Command to manually apply:

```ps
$key = Get-Item -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Run"
$key.GetValueNames() |
    Where-Object { $_ -like "MicrosoftEdgeAutoLaunch_*" } |
    ForEach-Object { Remove-ItemProperty -Path $key.PSPath -Name $_ }
```

#### Notes:

* Removes the `MicrosoftEdgeAutoLaunch_*` Run entry that Edge adds to launch itself (`msedge.exe --win-session-start`) at sign-in
* Edge can recreate this entry, for example after an update, so it is removed on every run


### Edge Background Mode

Id to exclude: `EdgeBackgroundMode`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "BackgroundModeEnabled"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "BackgroundModeEnabled"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

* [Continue running background apps after Microsoft Edge closes](https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies#backgroundmodeenabled)
* Prevents Edge processes starting on sign-in and staying resident after Edge is closed


### Edge Desktop Search Bar

Id to exclude: `EdgeDesktopSearchBar`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "WebWidgetAllowed"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "WebWidgetAllowed"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

 * [Enable the Search bar ](https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies#webwidgetallowed)


### EdgeRecommendations

Id to exclude: `EdgeRecommendations`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "ShowRecommendationsEnabled"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "ShowRecommendationsEnabled"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

* [Allow feature recommendations and browser assistance notifications from Microsoft Edge](https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies#showrecommendationsenabled)
* Disables "Switch default search engine Microsoft Bing in Chrome" <br><img src="/src/SwitchToBingInChrome.png" height="200px">


### Explorer 3D Objects

Id to exclude: `Explorer3DObjects`

#### Command to manually apply:

```ps
Remove-Item -Path "Registry::HKLM\Software\Microsoft\Windows\CurrentVersion\Explorer\MyComputer\NameSpace\{0DB7E03F-FC29-4DC6-9020-FF41B59E513A}"
```

#### Command to manually revert:

```ps
New-Item -Path "Registry::HKLM\Software\Microsoft\Windows\CurrentVersion\Explorer\MyComputer\NameSpace\{0DB7E03F-FC29-4DC6-9020-FF41B59E513A}" -Value ""
````


### Feedback Hub

Id to exclude: `FeedbackHub`

Uninstalls `Feedback Hub` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Feedback Hub" --exact --all-versions
```


### FileExtensions

Id to exclude: `FileExtensions`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced"`
                 -Name "HideFileExt"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced"`
                 -Name "HideFileExt"`
                 -Type "DWord"`
                 -Value "1"
```


### FilmsAndTV

Id to exclude: `FilmsAndTV`

Uninstalls `Films & TV` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Films & TV" --exact --all-versions
```


### Games

Id to exclude: `Games`

#### Solitaire & Casual Games

Uninstalls `Solitaire & Casual Games` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Solitaire & Casual Games" --exact --all-versions
```


#### Microsoft Solitaire Collection

Uninstalls `Microsoft Solitaire Collection` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Microsoft Solitaire Collection" --exact --all-versions
```



### Get Help

Id to exclude: `GetHelp`

Uninstalls `Get Help` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Get Help" --exact --all-versions
```


### Internet Connection Sharing

Id to exclude: `InternetConnectionSharing`

Uninstalls `SharedAccess` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "SharedAccess" --exact --all-versions
```


### Lock Screen Ads

Id to exclude: `LockScreenAds`

#### RotatingLockScreenOverlayEnabled

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "RotatingLockScreenOverlayEnabled"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "RotatingLockScreenOverlayEnabled"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

 * [Configure Windows Spotlight on the lock screen](https://learn.microsoft.com/en-us/windows/configuration/windows-spotlight)


#### SubscribedContent

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "SubscribedContent-338387Enabled"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "SubscribedContent-338387Enabled"`
                 -Type "DWord"`
                 -Value "1"
```


#### SubscribedContent-338389Enabled

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "SubscribedContent-338389Enabled"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "SubscribedContent-338389Enabled"`
                 -Type "DWord"`
                 -Value "1"
```


#### SubscribedContent-353696Enabled

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "SubscribedContent-353696Enabled"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "SubscribedContent-353696Enabled"`
                 -Type "DWord"`
                 -Value "1"
```


#### SubscribedContent-353698Enabled

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "SubscribedContent-353698Enabled"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "SubscribedContent-353698Enabled"`
                 -Type "DWord"`
                 -Value "1"
```



### Learn about this image

Id to exclude: `Learnaboutthisimage`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\HideDesktopIcons\NewStartPanel"`
                 -Name "{2cc5ca98-6485-489a-920e-b3e88a6ccce3}"`
                 -Type "DWord"`
                 -Value "1"
```

#### Command to manually revert:

```ps
Remove-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\HideDesktopIcons\NewStartPanel"`
                    -Name "{2cc5ca98-6485-489a-920e-b3e88a6ccce3}"
```

#### Notes:

* Removes "Learn about this image" from the desktop <br><img src="/src/LearnAboutThisImage.png" height="200px">
* [How to Remove the ‘Learn More About this Picture’ Icon in Windows 11](https://www.digitbin.com/remove-learn-about-this-picture-icon-windows-11/).


### Mail and Calendar

Id to exclude: `MailandCalendar`

Uninstalls `Mail and Calendar` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Mail and Calendar" --exact --all-versions
```


### Maps

Id to exclude: `Maps`

#### Windows Maps

Uninstalls `Windows Maps` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Windows Maps" --exact --all-versions
```


#### MapsBroker

##### Command to manually apply:

```ps
Stop-Service -Name "MapsBroker"
Set-Service -Name "MapsBroker"`
            -StartupType "Disabled"
```

##### Command to manually revert:

```ps
Set-Service -Name "MapsBroker"`
            -StartupType "Automatic"
Start-Service -Name "MapsBroker"
```


#### MapsToastTask

Disables the scheduled task `\Microsoft\Windows\Maps\MapsToastTask`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Maps\"`
                      -TaskName "MapsToastTask"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Maps\"`
                     -TaskName "MapsToastTask"
```

##### Notes:

 * Shows Maps related notifications


#### MapsUpdateTask

Disables the scheduled task `\Microsoft\Windows\Maps\MapsUpdateTask`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Maps\"`
                      -TaskName "MapsUpdateTask"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Maps\"`
                     -TaskName "MapsUpdateTask"
```

##### Notes:

 * Checks for updates to maps downloaded for offline use



### Media Player

Id to exclude: `MediaPlayer`

Uninstalls `Windows Media Player` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Windows Media Player" --exact --all-versions
```


### Mixed Reality Portal

Id to exclude: `MixedRealityPortal`

Uninstalls `Mixed Reality Portal` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Mixed Reality Portal" --exact --all-versions
```


### Movies and TV

Id to exclude: `MoviesandTV`

Uninstalls `Movies & TV` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Movies & TV" --exact --all-versions
```


### News

Id to exclude: `News`

#### Microsoft News

Uninstalls `Microsoft News` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Microsoft News" --exact --all-versions
```


#### News

Uninstalls `News` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "News" --exact --all-versions
```



### OneNote

Id to exclude: `OneNote`

Uninstalls `OneNote for Windows 10` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "OneNote for Windows 10" --exact --all-versions
```


### Pay

Id to exclude: `Pay`

Uninstalls `Microsoft Pay` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Microsoft Pay" --exact --all-versions
```


### People

Id to exclude: `People`

Uninstalls `Microsoft People` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Microsoft People" --exact --all-versions
```


### Photos

Id to exclude: `Photos`

Uninstalls `Microsoft Photos` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Microsoft Photos" --exact --all-versions
```


### Power Automate

Id to exclude: `PowerAutomate`

Uninstalls `Power Automate` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Power Automate" --exact --all-versions
```


### PowerShell Unrestricted

Id to exclude: `PowerShellUnrestricted`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Microsoft\PowerShell\1\ShellIds\Microsoft.PowerShell"`
                 -Name "ExecutionPolicy"`
                 -Type "String"`
                 -Value "Unrestricted"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Microsoft\PowerShell\1\ShellIds\Microsoft.PowerShell"`
                 -Name "ExecutionPolicy"`
                 -Type "String"`
                 -Value "Restricted"
```


### Print 3D

Id to exclude: `Print3D`

Uninstalls `Print 3D` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Print 3D" --exact --all-versions
```


### Restart Apps

Id to exclude: `RestartApps`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows NT\CurrentVersion\Winlogon"`
                 -Name "RestartApps"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows NT\CurrentVersion\Winlogon"`
                 -Name "RestartApps"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

 * Disables 'Automatically save my restartable apps and restart them when I sign back in', which reopens apps such as Edge after a reboot


### Skype

Id to exclude: `Skype`

Uninstalls `Skype` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Skype" --exact --all-versions
```

#### Notes:

 * [AppStore: Skype](https://apps.microsoft.com/store/detail/skype/9WZDNCRFJ364)


### Spotify

Id to exclude: `Spotify`

Uninstalls `Spotify Music` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Spotify Music" --exact --all-versions
```


### Startup boost

Id to exclude: `Startupboost`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "StartupBoostEnabled"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "StartupBoostEnabled"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

 * [Microsoft Edge Startup boost](https://www.microsoft.com/en-us/edge/features/startup-boost)


### Start Menu Recommendations

Id to exclude: `StartMenuRecommendations`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\Explorer"`
                 -Name "HideRecommendedSection"`
                 -Type "DWord"`
                 -Value "1"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\Explorer"`
                 -Name "HideRecommendedSection"`
                 -Type "DWord"`
                 -Value "0"
```

#### Notes:

 * The parent path `HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Explorer` may need to be created if it doesn;t exist
 * [Policy CSP - Start / hiderecommendedsection](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-start#hiderecommendedsection)


### Sticky Notes

Id to exclude: `StickyNotes`

Uninstalls `Microsoft Sticky Notes` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Microsoft Sticky Notes" --exact --all-versions
```

#### Notes:

 * [AppStore: Sticky Notes](https://apps.microsoft.com/store/detail/microsoft-sticky-notes/9NBLGGH4QGHW)


### TaskBar Search

Id to exclude: `TaskBarSearch`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Search"`
                 -Name "SearchboxTaskbarMode"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Search"`
                 -Name "SearchboxTaskbarMode"`
                 -Type "DWord"`
                 -Value "1"
```


### Task View

Id to exclude: `TaskView`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"`
                 -Name "ShowTaskViewButton"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"`
                 -Name "ShowTaskViewButton"`
                 -Type "DWord"`
                 -Value "1"
```


### Teams Installer

Id to exclude: `TeamsInstaller`

Uninstalls `Teams Machine-Wide Installer` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Teams Machine-Wide Installer" --exact --all-versions
```

#### Notes:

 * [Bulk install Teams using Windows Installer](https://learn.microsoft.com/en-us/microsoftteams/msi-deployment)


### Telemetry

Id to exclude: `Telemetry`

#### Allow Telemetry

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"`
                 -Name "AllowTelemetry"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"`
                 -Name "AllowTelemetry"`
                 -Type "DWord"`
                 -Value "1"
```


#### Legacy Allow Telemetry value

##### Command to manually apply:

```ps
Remove-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"`
                    -Name "Allow Telemetry"
```

##### Notes:

* Removes the stale `Allow Telemetry` value (note the space) written by WinDebloat 0.3.0 to 1.14.0
* Windows only reads `AllowTelemetry`, so the stale value never had any effect and is safe to remove


#### EnableActivityFeed

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\System"`
                 -Name "EnableActivityFeed"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\System"`
                 -Name "EnableActivityFeed"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

* Disables the Activity Feed (Timeline)
* [Policy CSP - Privacy](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy)


#### PublishUserActivities

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\System"`
                 -Name "PublishUserActivities"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\System"`
                 -Name "PublishUserActivities"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

* Stops Windows publishing user activities to the Activity Feed
* [Policy CSP - Privacy](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy)


#### UploadUserActivities

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\System"`
                 -Name "UploadUserActivities"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\System"`
                 -Name "UploadUserActivities"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

* Stops Windows uploading user activities to the cloud
* [Policy CSP - Privacy](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy)


#### DoNotShowFeedbackNotifications

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"`
                 -Name "DoNotShowFeedbackNotifications"`
                 -Type "DWord"`
                 -Value "1"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"`
                 -Name "DoNotShowFeedbackNotifications"`
                 -Type "DWord"`
                 -Value "0"
```

##### Notes:

* Stops Windows prompting for feedback
* [Manage connections from Windows to Microsoft services - Feedback & diagnostics](https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services#1816-feedback--diagnostics)


#### Start_TrackProgs

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"`
                 -Name "Start_TrackProgs"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"`
                 -Name "Start_TrackProgs"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

 * Stops tracking app launches used for `Most used` in the Start menu and search


#### DiagTrack

##### Command to manually apply:

```ps
Stop-Service -Name "DiagTrack"
Set-Service -Name "DiagTrack"`
            -StartupType "Disabled"
```

##### Command to manually revert:

```ps
Set-Service -Name "DiagTrack"`
            -StartupType "Automatic"
Start-Service -Name "DiagTrack"
```


#### AITEnable

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat"`
                 -Name "AITEnable"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat"`
                 -Name "AITEnable"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

* Turns off the Application Telemetry engine, which tracks how applications use Windows components
* Group policy: `Computer Configuration` > `Administrative Templates` > `Windows Components` > `Application Compatibility` > `Turn off Application Telemetry`
* [Policy CSP - ADMX_AppCompat](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-appcompat#appcompatturnoffapplicationimpacttelemetry)


#### DisableInventory

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat"`
                 -Name "DisableInventory"`
                 -Type "DWord"`
                 -Value "1"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat"`
                 -Name "DisableInventory"`
                 -Type "DWord"`
                 -Value "0"
```

##### Notes:

* Turns off the Inventory Collector, which inventories applications, files, devices, and drivers and sends the information to Microsoft
* Group policy: `Computer Configuration` > `Administrative Templates` > `Windows Components` > `Application Compatibility` > `Turn off Inventory Collector`
* [Policy CSP - ADMX_AppCompat](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-appcompat#appcompatturnoffprograminventory)


#### Microsoft Compatibility Appraiser

Disables the scheduled task `\Microsoft\Windows\Application Experience\Microsoft Compatibility Appraiser`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Application Experience\"`
                      -TaskName "Microsoft Compatibility Appraiser"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Application Experience\"`
                     -TaskName "Microsoft Compatibility Appraiser"
```

##### Notes:

* Runs `CompatTelRunner.exe` (shown as `Microsoft Compatibility Telemetry` in Task Manager) to collect compatibility telemetry
* Exists on older builds of Windows. Skipped when the task does not exist


#### Microsoft Compatibility Appraiser Exp

Disables the scheduled task `\Microsoft\Windows\Application Experience\Microsoft Compatibility Appraiser Exp`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Application Experience\"`
                      -TaskName "Microsoft Compatibility Appraiser Exp"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Application Experience\"`
                     -TaskName "Microsoft Compatibility Appraiser Exp"
```

##### Notes:

 * Runs `CompatTelRunner.exe` (shown as `Microsoft Compatibility Telemetry` in Task Manager) to collect compatibility telemetry


#### MareBackup

Disables the scheduled task `\Microsoft\Windows\Application Experience\MareBackup`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Application Experience\"`
                      -TaskName "MareBackup"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Application Experience\"`
                     -TaskName "MareBackup"
```

##### Notes:

 * Runs `CompatTelRunner.exe` (shown as `Microsoft Compatibility Telemetry` in Task Manager) to update the software inventory, run the compatibility appraiser, and back up compatibility data


#### CEIPEnable

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\SQMClient\Windows"`
                 -Name "CEIPEnable"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\SQMClient\Windows"`
                 -Name "CEIPEnable"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

* Opts all users out of the Windows Customer Experience Improvement Program (CEIP), which collects hardware configuration and usage data
* The CEIP scheduled tasks below, the Application Telemetry engine, and the Inventory Collector do nothing when CEIP is off
* Group policy: `Computer Configuration` > `Administrative Templates` > `System` > `Internet Communication Management` > `Internet Communication settings` > `Turn off Windows Customer Experience Improvement Program`


#### Consolidator

Disables the scheduled task `\Microsoft\Windows\Customer Experience Improvement Program\Consolidator`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Customer Experience Improvement Program\"`
                      -TaskName "Consolidator"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Customer Experience Improvement Program\"`
                     -TaskName "Consolidator"
```

##### Notes:

 * Runs `wsqmcons.exe`, which collects and sends CEIP usage data to Microsoft


#### UsbCeip

Disables the scheduled task `\Microsoft\Windows\Customer Experience Improvement Program\UsbCeip`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Customer Experience Improvement Program\"`
                      -TaskName "UsbCeip"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Customer Experience Improvement Program\"`
                     -TaskName "UsbCeip"
```

##### Notes:

 * Collects USB statistics and sends them to Microsoft as part of CEIP


#### Proxy

Disables the scheduled task `\Microsoft\Windows\Autochk\Proxy`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Autochk\"`
                      -TaskName "Proxy"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Autochk\"`
                     -TaskName "Proxy"
```

##### Notes:

 * Collects and uploads autochk (disk check) usage data as part of CEIP


#### Microsoft-Windows-DiskDiagnosticDataCollector

Disables the scheduled task `\Microsoft\Windows\DiskDiagnostic\Microsoft-Windows-DiskDiagnosticDataCollector`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\DiskDiagnostic\"`
                      -TaskName "Microsoft-Windows-DiskDiagnosticDataCollector"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\DiskDiagnostic\"`
                     -TaskName "Microsoft-Windows-DiskDiagnosticDataCollector"
```

##### Notes:

 * Reports disk and system information to Microsoft as part of CEIP


#### Device

Disables the scheduled task `\Microsoft\Windows\Device Information\Device`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Device Information\"`
                      -TaskName "Device"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Device Information\"`
                     -TaskName "Device"
```

##### Notes:

 * Runs `devicecensus.exe`, which collects device information for Windows diagnostic data


#### Device User

Disables the scheduled task `\Microsoft\Windows\Device Information\Device User`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Device Information\"`
                      -TaskName "Device User"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Device Information\"`
                     -TaskName "Device User"
```

##### Notes:

 * Runs `devicecensus.exe` for the signed in user, which collects device information for Windows diagnostic data


#### DmClient

Disables the scheduled task `\Microsoft\Windows\Feedback\Siuf\DmClient`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Feedback\Siuf\"`
                      -TaskName "DmClient"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Feedback\Siuf\"`
                     -TaskName "DmClient"
```

##### Notes:

 * Runs `dmclient.exe`, which downloads the questions used by Windows feedback prompts (System Initiated User Feedback)


#### DmClientOnScenarioDownload

Disables the scheduled task `\Microsoft\Windows\Feedback\Siuf\DmClientOnScenarioDownload`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Feedback\Siuf\"`
                      -TaskName "DmClientOnScenarioDownload"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Feedback\Siuf\"`
                     -TaskName "DmClientOnScenarioDownload"
```

##### Notes:

 * Runs `dmclient.exe`, which downloads the questions used by Windows feedback prompts (System Initiated User Feedback)


#### SustainabilityTelemetry

Disables the scheduled task `\Microsoft\Windows\Sustainability\SustainabilityTelemetry`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Sustainability\"`
                      -TaskName "SustainabilityTelemetry"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Sustainability\"`
                     -TaskName "SustainabilityTelemetry"
```

##### Notes:

 * Sends sustainability telemetry events



### Tips

Id to exclude: `Tips`

Uninstalls `Microsoft Tips` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Microsoft Tips" --exact --all-versions
```


### To Do

Id to exclude: `ToDo`

Uninstalls `Microsoft To Do` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Microsoft To Do" --exact --all-versions
```

#### Notes:

 * [AppStore: To Do](https://apps.microsoft.com/store/detail/microsoft-to-do-lists-tasks-reminders/9NBLGGH5R558)


### Weather

Id to exclude: `Weather`

Uninstalls `MSN Weather` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "MSN Weather" --exact --all-versions
```


### Web Experience Pack

Id to exclude: `WebExperiencePack`

Uninstalls `Windows Web Experience Pack` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Windows Web Experience Pack" --exact --all-versions
```


### Start Menu Store Search

Id to exclude: `StartMenuStoreSearch`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\SearchSettings"`
                 -Name "IsStoreSuggestionsEnabled"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\SearchSettings"`
                 -Name "IsStoreSuggestionsEnabled"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

* Removes the "Store" section (suggested Microsoft Store apps and games) from Start menu / Windows Search results <br><img src="/src/StartMenuStoreSearch.png" height="200px">
* Equivalent to Settings > Privacy & security > Search > Show suggested search results > Microsoft Store > Off


### Start Menu Web Search

Id to exclude: `StartMenuWebSearch`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\SOFTWARE\Policies\Microsoft\Windows\Explorer"`
                 -Name "DisableSearchBoxSuggestions"`
                 -Type "DWord"`
                 -Value "1"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\SOFTWARE\Policies\Microsoft\Windows\Explorer"`
                 -Name "DisableSearchBoxSuggestions"`
                 -Type "DWord"`
                 -Value "0"
```


### Welcome Experience

Id to exclude: `WelcomeExperience`

#### SubscribedContent-310093Enabled

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "SubscribedContent-310093Enabled"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"`
                 -Name "SubscribedContent-310093Enabled"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

 * Turns off `Show me the Windows welcome experience after updates and when signed in to show what's new and suggested`


#### ScoobeSystemSettingEnabled

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement"`
                 -Name "ScoobeSystemSettingEnabled"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement"`
                 -Name "ScoobeSystemSettingEnabled"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

 * Turns off `Suggest ways to get the most out of Windows and finish setting up this device`. Stops the post-update "Get Started" screen that promotes apps such as WhatsApp, Spotify, LinkedIn, TikTok, Duolingo, and Netflix



### Whiteboard

Id to exclude: `Whiteboard`

Uninstalls `Microsoft Whiteboard` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Microsoft Whiteboard" --exact --all-versions
```


### Widgets

Id to exclude: `Widgets`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Dsh"`
                 -Name "AllowNewsAndInterests"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Remove-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Dsh"`
                    -Name "AllowNewsAndInterests"
```

#### Notes:

* [Disable Widgets via policy](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-newsandinterests#allownewsandinterests). The `TaskbarDa` value is protected by the User Choice Protection Driver on recent Windows 11 builds and cannot be written.
* Recent versions of the User Choice Protection Driver (UCPD.sys) also block writes to `AllowNewsAndInterests`, even for administrators. See [kolbi.cz: UCPD.sys part 2](https://kolbi.cz/blog/2025/07/15/ucpd-sys-userchoice-protection-driver-part-2/) and [Winhance: Show Widgets fails because UCPD blocks AllowNewsAndInterests](https://github.com/memstechtips/Winhance/issues/780).
* When the write is blocked, the value is applied through local Group Policy instead. This is the same as setting `Computer Configuration > Administrative Templates > Windows Components > Widgets > Allow widgets` to `Disabled` in gpedit. To revert, set that policy back to `Not Configured`.


### Xbox

Id to exclude: `Xbox`

#### Xbox TCUI

Uninstalls `Xbox TCUI` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Xbox TCUI" --exact --all-versions
```


#### Xbox Console Companion

Uninstalls `Xbox Console Companion` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Xbox Console Companion" --exact --all-versions
```


#### Xbox Game Bar Plugin

Uninstalls `Xbox Game Bar Plugin` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Xbox Game Bar Plugin" --exact --all-versions
```


#### Xbox Identity Provider

Uninstalls `Xbox Identity Provider` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Xbox Identity Provider" --exact --all-versions
```


#### Xbox Game Speech Window

Uninstalls `Xbox Game Speech Window` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Xbox Game Speech Window" --exact --all-versions
```


#### Xbox Game Bar

Uninstalls `Xbox Game Bar` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Xbox Game Bar" --exact --all-versions
```


#### Xbox Accessories

Uninstalls `Xbox Accessories` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Xbox Accessories" --exact --all-versions
```


#### Xbox

Uninstalls `Xbox` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Xbox" --exact --all-versions
```


#### XblGameSaveTask

Disables the scheduled task `\Microsoft\XblGameSave\XblGameSaveTask`.

##### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\XblGameSave\"`
                      -TaskName "XblGameSaveTask"
```

##### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\XblGameSave\"`
                     -TaskName "XblGameSaveTask"
```

##### Notes:

 * Syncs Xbox game saves. Not needed once the Xbox apps are removed



## Optional Items Removed / Disabled


### Clock

Id to include: `Clock`

#### Windows Clock

Uninstalls `Windows Clock` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Windows Clock" --exact --all-versions
```

##### Notes:

 * [AppStore: Windows Clock](https://apps.microsoft.com/store/detail/windows-clock/9WZDNCRFJ3PR)


#### Windows Alarms & Clock

Uninstalls `Windows Alarms & Clock` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Windows Alarms & Clock" --exact --all-versions
```



### Copilot

Id to include: `Copilot`

#### Microsoft Copilot

Uninstalls `Microsoft Copilot` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Microsoft Copilot" --exact --all-versions
```


#### Microsoft 365 Copilot

Uninstalls `Microsoft 365 Copilot` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Microsoft 365 Copilot" --exact --all-versions
```


#### Microsoft 365 (Office)

Uninstalls `Microsoft 365 (Office)` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Microsoft 365 (Office)" --exact --all-versions
```


#### Copilot

Uninstalls `Copilot` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "Copilot" --exact --all-versions
```


#### Explorer: Ask Copilot (HKLM)

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked"`
                 -Name "{CB3B0003-8088-4EDE-8769-8B354AB2FF8C}"`
                 -Type "String"`
                 -Value ""
```

##### Command to manually revert:

```ps
Remove-ItemProperty -Path "Registry::HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked"`
                    -Name "{CB3B0003-8088-4EDE-8769-8B354AB2FF8C}"
```

##### Notes:

 * Remove 'Ask Copilot' from Right-Click Menu in File Explorer.


#### Explorer: Ask Copilot (HKCU)

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked"`
                 -Name "{CB3B0003-8088-4EDE-8769-8B354AB2FF8C}"`
                 -Type "String"`
                 -Value ""
```

##### Command to manually revert:

```ps
Remove-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked"`
                    -Name "{CB3B0003-8088-4EDE-8769-8B354AB2FF8C}"
```

##### Notes:

 * Remove 'Ask Copilot' from Right-Click Menu in File Explorer (per-user hive — required on recent Windows 11 builds). Restart Explorer to take effect.


#### Copilot Notepad

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\WindowsNotepad"`
                 -Name "DisableAIFeatures"`
                 -Type "DWord"`
                 -Value "1"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\WindowsNotepad"`
                 -Name "DisableAIFeatures"`
                 -Type "DWord"`
                 -Value "0"
```



### Consumer Features

Id to include: `ConsumerFeatures`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\CloudContent"`
                 -Name "DisableWindowsConsumerFeatures"`
                 -Type "DWord"`
                 -Value "1"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\CloudContent"`
                 -Name "DisableWindowsConsumerFeatures"`
                 -Type "DWord"`
                 -Value "0"
```

#### Notes:

* Stops Windows silently installing promoted and suggested apps (e.g. Candy Crush, TikTok)
* Fully effective on Pro/Enterprise/Education editions; the effect on Home is limited in recent builds
* [admx.help: DisableWindowsConsumerFeatures](https://admx.help/?Category=Windows_10_2016&Policy=Microsoft.Policies.CloudContent::DisableWindowsConsumerFeatures)


### Customize This Folder

Id to include: `CustomizeThisFolder`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\Explorer"`
                 -Name "NoCustomizeThisFolder"`
                 -Type "DWord"`
                 -Value "1"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\Explorer"`
                 -Name "NoCustomizeThisFolder"`
                 -Type "DWord"`
                 -Value "0"
```

#### Notes:

* Removes Explorer "Customize this folder" functionality. Both from the context menu and from the properties tab.


### Default Browser Prompt

Id to include: `DefaultBrowserPrompt`

#### Chrome DefaultBrowserSettingEnabled

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Policies\Google\Chrome"`
                 -Name "DefaultBrowserSettingEnabled"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Policies\Google\Chrome"`
                 -Name "DefaultBrowserSettingEnabled"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

* Disables the prompt to set chrome as the default browser
* Use [Change Default Apps in Windows](https://support.microsoft.com/en-au/windows/change-default-apps-in-windows-e5d82cad-17d1-c53b-3505-f10a32e1894d) to manually control the default browser


#### Edge DefaultBrowserSettingEnabled

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Policies\Microsoft\Edge"`
                 -Name "DefaultBrowserSettingEnabled"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Policies\Microsoft\Edge"`
                 -Name "DefaultBrowserSettingEnabled"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

* Disables the prompt to set edge as the default browser
* Use [Change Default Apps in Windows](https://support.microsoft.com/en-au/windows/change-default-apps-in-windows-e5d82cad-17d1-c53b-3505-f10a32e1894d) to manually control the default browser



### DevHome

Id to include: `DevHome`

Uninstalls `Microsoft.DevHome` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --id "Microsoft.DevHome" --all-versions --exact
```

#### Notes:

 * [Dev Home](https://learn.microsoft.com/en-us/windows/dev-home/)


### dotnet

Id to include: `dotnet`

#### dotnetTelemetry

Sets environment variable `DOTNET_CLI_TELEMETRY_OPTOUT` to `true`.

##### Command to manually apply:

```ps
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "true";
```

##### Notes:

 * [Opt out of .NET SDK and .NET CLI telemetry](https://learn.microsoft.com/en-us/dotnet/core/tools/telemetry#how-to-opt-out)


#### dotnetWorkloadUpdateNotify

Sets environment variable `DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE` to `true`.

##### Command to manually apply:

```ps
$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = "true";
```

##### Notes:

 * Disables the .NET SDK background check for workload updates, which leaves `dotnet-sdk-advertising-temp` directories in `%TEMP%`. Use `dotnet workload update` to update workloads manually



### Developer Mode

Id to include: `DeveloperMode`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\Appx"`
                 -Name "AllowDevelopmentWithoutDevLicense"`
                 -Type "DWord"`
                 -Value "1"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\Appx"`
                 -Name "AllowDevelopmentWithoutDevLicense"`
                 -Type "DWord"`
                 -Value "0"
```

#### Notes:

 * [Developer Mode features and debugging](https://learn.microsoft.com/en-us/windows/apps/get-started/developer-mode-features-and-debugging)


### Edge Bing SideBar

Id to include: `EdgeBingSideBar`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "HubsSidebarEnabled"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "HubsSidebarEnabled"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

* [Microsoft Edge now has a Bing AI chatbot sidebar](https://www.theverge.com/2023/3/14/23639375/microsoft-edge-bing-ai-sidebar-chatbot-feature)
* Disables the Edge Bing Sidebar <br><img src="/src/edgeBingIcon.png" height="200px">


### Edge Default Location To Blank

Id to include: `EdgeDefaultLocationToBlank`

#### HomepageLocation

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "HomepageLocation"`
                 -Type "String"`
                 -Value "about:blank"
```

##### Command to manually revert:

```ps
Remove-ItemProperty -Path "Registry::HKCU\SOFTWARE\Policies\Microsoft\Edge"`
                    -Name "HomepageLocation"
```

##### Notes:

 * [Set home page to blank](https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies#homepagelocation)


#### NewTabPageLocation

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\SOFTWARE\Policies\Microsoft\Edge"`
                 -Name "NewTabPageLocation"`
                 -Type "String"`
                 -Value "about:blank"
```

##### Command to manually revert:

```ps
Remove-ItemProperty -Path "Registry::HKCU\SOFTWARE\Policies\Microsoft\Edge"`
                    -Name "NewTabPageLocation"
```

##### Notes:

 * [Set new tab to blank](https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies#newtabpagelocation)



### Error Reporting

Id to include: `ErrorReporting`

Disables the scheduled task `\Microsoft\Windows\Windows Error Reporting\QueueReporting`.

#### Command to manually apply:

```ps
Disable-ScheduledTask -TaskPath "\Microsoft\Windows\Windows Error Reporting\"`
                      -TaskName "QueueReporting"
```

#### Command to manually revert:

```ps
Enable-ScheduledTask -TaskPath "\Microsoft\Windows\Windows Error Reporting\"`
                     -TaskName "QueueReporting"
```

#### Notes:

* Runs `wermgr.exe -upload`, which processes queued Windows Error Reporting reports and uploads crash reports to Microsoft
* Optional since crash reports help Microsoft find and fix the cause of crashes


### Explorer Classic Menu

Id to include: `ExplorerClassicMenu`

#### Command to manually apply:

```ps
New-Item -Path "Registry::HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32" -Value ""
````

#### Command to manually revert:

```ps
Remove-Item -Path "Registry::HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32"
```


### Game Assist

Id to include: `GameAssist`

Uninstalls `Microsoft Edge Game Assist` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Microsoft Edge Game Assist" --exact --all-versions
```


### Give Access To

Id to include: `GiveAccessTo`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked"`
                 -Name "{f81e9010-6ea4-11ce-a7ff-00aa003ca9f6}"`
                 -Type "String"`
                 -Value ""
```

#### Command to manually revert:

```ps
Remove-ItemProperty -Path "Registry::HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked"`
                    -Name "{f81e9010-6ea4-11ce-a7ff-00aa003ca9f6}"
```

#### Notes:

* Removes Explorer "Give access to" functionality. Both from the context menu and from the properties tab.


### Health Check

Id to include: `HealthCheck`

Uninstalls `Windows PC Health Check` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Windows PC Health Check" --exact --all-versions
```

#### Notes:

 * [How to use the PC Health Check app](https://support.microsoft.com/en-us/windows/how-to-use-the-pc-health-check-app-9c8abd9b-03ba-4e67-81ef-36f37caa7844)


### HP Vendorware

Id to include: `HP`

#### HP Desktop Support Utilities

Uninstalls `HP Desktop Support Utilities` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "HP Desktop Support Utilities" --exact --all-versions
```


#### HP Documentation

Uninstalls `HP Documentation` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "HP Documentation" --exact --all-versions
```


#### HP Notifications

Uninstalls `HP Notifications` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "HP Notifications" --exact --all-versions
```


#### HPHelp

Uninstalls `HPHelp` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --name "HPHelp" --exact --all-versions
```


#### HpTouchpointAnalyticsService

##### Command to manually apply:

```ps
Stop-Service -Name "HpTouchpointAnalyticsService"
Set-Service -Name "HpTouchpointAnalyticsService"`
            -StartupType "Disabled"
```

##### Command to manually revert:

```ps
Set-Service -Name "HpTouchpointAnalyticsService"`
            -StartupType "Automatic"
Start-Service -Name "HpTouchpointAnalyticsService"
```


#### HPAppHelperCap

##### Command to manually apply:

```ps
Stop-Service -Name "HPAppHelperCap"
Set-Service -Name "HPAppHelperCap"`
            -StartupType "Disabled"
```

##### Command to manually revert:

```ps
Set-Service -Name "HPAppHelperCap"`
            -StartupType "Automatic"
Start-Service -Name "HPAppHelperCap"
```


#### HPDiagsCap

##### Command to manually apply:

```ps
Stop-Service -Name "HPDiagsCap"
Set-Service -Name "HPDiagsCap"`
            -StartupType "Disabled"
```

##### Command to manually revert:

```ps
Set-Service -Name "HPDiagsCap"`
            -StartupType "Automatic"
Start-Service -Name "HPDiagsCap"
```


#### HPSysInfoCap

##### Command to manually apply:

```ps
Stop-Service -Name "HPSysInfoCap"
Set-Service -Name "HPSysInfoCap"`
            -StartupType "Disabled"
```

##### Command to manually revert:

```ps
Set-Service -Name "HPSysInfoCap"`
            -StartupType "Automatic"
Start-Service -Name "HPSysInfoCap"
```


#### hpsvcsscan

##### Command to manually apply:

```ps
Stop-Service -Name "hpsvcsscan"
Set-Service -Name "hpsvcsscan"`
            -StartupType "Disabled"
```

##### Command to manually revert:

```ps
Set-Service -Name "hpsvcsscan"`
            -StartupType "Automatic"
Start-Service -Name "hpsvcsscan"
```


#### HotKeyServiceDSU

##### Command to manually apply:

```ps
Stop-Service -Name "HotKeyServiceDSU"
Set-Service -Name "HotKeyServiceDSU"`
            -StartupType "Disabled"
```

##### Command to manually revert:

```ps
Set-Service -Name "HotKeyServiceDSU"`
            -StartupType "Automatic"
Start-Service -Name "HotKeyServiceDSU"
```



### Office 365

Id to include: `Office365`

Uninstalls `Microsoft 365 (Office)` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Microsoft 365 (Office)" --exact --all-versions
```


### Office Cloud Files

Id to include: `OfficeCloudFiles`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"`
                 -Name "ShowCloudFilesInQuickAccess"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"`
                 -Name "ShowCloudFilesInQuickAccess"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

* Disables Office cloud files in explorer<br>
  <img src="/src/OfficeExplorer.png" height="200px"><br>
  <img src="/src/OfficeExplorerDialog.png" height="150px"><br>
  <img src="/src/OfficeExplorerOptions.png" height="300px">


### OneDrive

Id to include: `OneDrive`

Uninstalls `Microsoft.OneDrive` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --id "Microsoft.OneDrive" --all-versions --exact
```

#### Notes:

 * [OneDrive Personal Cloud Storage](https://www.microsoft.com/en-au/microsoft-365/onedrive/online-cloud-storage)


### Phone Link

Id to include: `PhoneLink`

Uninstalls `Phone Link` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Phone Link" --exact --all-versions
```

#### Notes:

 * [AppStore: Phone Link](https://apps.microsoft.com/store/detail/phone-link/9NMPJ99VJBWV)


### Printer

Id to include: `Printer`

#### Command to manually apply:

```ps
Stop-Service -Name "Spooler"
Set-Service -Name "Spooler"`
            -StartupType "Disabled"
```

#### Command to manually revert:

```ps
Set-Service -Name "Spooler"`
            -StartupType "Automatic"
Start-Service -Name "Spooler"
```


### Program Compatibility Assistant

Id to include: `ProgramCompatibilityAssistant`

#### Command to manually apply:

```ps
Stop-Service -Name "PcaSvc"
Set-Service -Name "PcaSvc"`
            -StartupType "Disabled"
```

#### Command to manually revert:

```ps
Set-Service -Name "PcaSvc"`
            -StartupType "Automatic"
Start-Service -Name "PcaSvc"
```


### Quick Assist

Id to include: `QuickAssist`

Uninstalls `Quick Assist` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Quick Assist" --exact --all-versions
```

#### Notes:

 * [Solve PC problems over a remote connection](https://support.microsoft.com/en-us/windows/solve-pc-problems-over-a-remote-connection-b077e31a-16f4-2529-1a47-21f6a9040bf3)


### Recall

Id to include: `Recall`

#### DisableAIDataAnalysis

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI"`
                 -Name "DisableAIDataAnalysis"`
                 -Type "DWord"`
                 -Value "1"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI"`
                 -Name "DisableAIDataAnalysis"`
                 -Type "DWord"`
                 -Value "0"
```

##### Notes:

* Stops Windows saving screen snapshots for Recall (AI screen capture and analysis)
* Requires Windows 11 24H2 or later. Note the policy key is `WindowsAI`, not `WindowsCopilot`
* [Policy CSP - WindowsAI / DisableAIDataAnalysis](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai#disableaidataanalysis)


#### DisableClickToDo

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI"`
                 -Name "DisableClickToDo"`
                 -Type "DWord"`
                 -Value "1"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI"`
                 -Name "DisableClickToDo"`
                 -Type "DWord"`
                 -Value "0"
```

##### Notes:

* Disables Click to Do (screenshots the screen and analyzes it to suggest actions) and removes its entry points
* [Policy CSP - WindowsAI / DisableClickToDo](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai#disableclicktodo)


#### AllowRecallEnablement

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI"`
                 -Name "AllowRecallEnablement"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI"`
                 -Name "AllowRecallEnablement"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

* Disables the Recall optional component and removes the Recall bits from the device
* Any previously saved snapshots are deleted
* Requires a restart to take effect
* Requires Windows 11 24H2 or later
* [Policy CSP - WindowsAI / AllowRecallEnablement](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai#allowrecallenablement)



### Store Notifications

Id to include: `StoreNotifications`

#### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings\Microsoft.WindowsStore_8wekyb3d8bbwe!App"`
                 -Name "Enabled"`
                 -Type "DWord"`
                 -Value "0"
```

#### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings\Microsoft.WindowsStore_8wekyb3d8bbwe!App"`
                 -Name "Enabled"`
                 -Type "DWord"`
                 -Value "1"
```

#### Notes:

* Disables toast notifications from the Microsoft Store, such as the "PC Game Pass is included" promotional popup offering a free 3 months of Game Pass <br><img src="/src/StoreNotifications.png" height="200px">
* Equivalent to Settings > Notifications > Microsoft Store > Off


### Teams

Id to include: `Teams`

#### Microsoft.Teams.Classic

Uninstalls `Microsoft.Teams.Classic` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --id "Microsoft.Teams.Classic" --all-versions --exact
```

##### Notes:

 * [Microsoft Teams](https://www.microsoft.com/en-au/microsoft-teams/group-chat-software)


#### Microsoft.Teams.Free

Uninstalls `Microsoft.Teams.Free` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --id "Microsoft.Teams.Free" --all-versions --exact
```


#### Microsoft.Teams

Uninstalls `Microsoft.Teams` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

##### Command to manually apply:

```ps
winget uninstall --id "Microsoft.Teams" --all-versions --exact
```



### Text and Image Generation

Id to include: `TextandImageGeneration`

#### LetAppsAccessSystemAIModels

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\AppPrivacy"`
                 -Name "LetAppsAccessSystemAIModels"`
                 -Type "DWord"`
                 -Value "2"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\Windows\AppPrivacy"`
                 -Name "LetAppsAccessSystemAIModels"`
                 -Type "DWord"`
                 -Value "0"
```

##### Notes:

* Force denies apps use of the on-device generative AI models (`Settings` > `Privacy & security` > `Text and image generation`) <br><img src="/src/TextAndImageGeneration.png" height="200px">
* Policy values: `0` = user in control, `1` = force allow, `2` = force deny
* Group policy: `Computer Configuration` > `Administrative Templates` > `Windows Components` > `App Privacy` > `Let Windows apps make use of Text and image generation features of Windows`


#### Text and image generation (HKLM)

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\systemAIModels"`
                 -Name "Value"`
                 -Type "String"`
                 -Value "Deny"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\systemAIModels"`
                 -Name "Value"`
                 -Type "String"`
                 -Value "Allow"
```

##### Notes:

 * Turns off the device wide `Text and image generation` toggle


#### Text and image generation (HKCU)

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\systemAIModels"`
                 -Name "Value"`
                 -Type "String"`
                 -Value "Deny"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKCU\Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\systemAIModels"`
                 -Name "Value"`
                 -Type "String"`
                 -Value "Allow"
```

##### Notes:

 * Turns off `Let apps use Text and image generation` for the current user



### Visual Studio Telemetry

Id to include: `VisualStudioTelemetry`

#### OptIn

##### Command to manually apply:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\VisualStudio\SQM"`
                 -Name "OptIn"`
                 -Type "DWord"`
                 -Value "0"
```

##### Command to manually revert:

```ps
Set-ItemProperty -Path "Registry::HKLM\SOFTWARE\Policies\Microsoft\VisualStudio\SQM"`
                 -Name "OptIn"`
                 -Type "DWord"`
                 -Value "1"
```

##### Notes:

* Opts out of the Visual Studio Customer Experience Improvement Program (VSCEIP), which is the source of the Visual Studio telemetry data
* [Visual Studio Customer Experience Improvement Program](https://learn.microsoft.com/en-us/visualstudio/ide/visual-studio-experience-improvement-program)


#### VSTelem

Deletes the directory `%LocalAppData%\Temp\VSTelem`.

##### Command to manually apply:

```ps
Remove-Item -Path "$env:LocalAppData\Temp\VSTelem" -Recurse -Force
```

##### Notes:

 * Deletes the cached VSCEIP telemetry data


#### VSTelem.Out

Deletes the directory `%LocalAppData%\Temp\VSTelem.Out`.

##### Command to manually apply:

```ps
Remove-Item -Path "$env:LocalAppData\Temp\VSTelem.Out" -Recurse -Force
```

##### Notes:

 * Deletes the cached VSCEIP telemetry output data



### Voice Recorder

Id to include: `VoiceRecorder`

Uninstalls `Windows Voice Recorder` using [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/).

#### Command to manually apply:

```ps
winget uninstall --name "Windows Voice Recorder" --exact --all-versions
```

<!-- endInclude -->


## Notes

 * [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/)
 * https://winget.run. An online registry of winget packages.
 * [ExplorerPatcher](https://github.com/valinet/ExplorerPatcher). A helpful to use in conjunction with this project to make Windows more usable.
 * [Start11](https://www.stardock.com/products/start11/). A third-party Start menu replacement. Removes the "Store" section (suggested apps and games) from Start menu search — content that cannot be disabled via registry, policy, or firewall on Windows 11 24H2 and later.
 * [Setting a single registry entry using PowerShell](https://learn.microsoft.com/en-us/powershell/scripting/samples/working-with-registry-entries#setting-a-single-registry-entry)


## Icons

[Elephant](https://thenounproject.com/icon/elephant-face-1557798/) designed by [Icons Producer](https://thenounproject.com/iconsproducer/) from [The Noun Project](https://thenounproject.com).

## Testing

Unit tests should be run with elevated privileges
