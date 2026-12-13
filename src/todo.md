# WinDebloat — candidate additions

Gap analysis of WinDebloat's current groups vs. mature debloaters (privacy.sexy, Win11Debloat).
All registry keys below were verified against Microsoft Learn / admx.help (not copied blindly — see the
Recall note for why that matters). Each maps to an existing `RegistryValueJob` / `DisableServiceJob` pattern.

Job signature for reference:
`RegistryValueJob(Hive, Key, KeyName/*value name*/, ApplyValue, RevertValue, Name, Kind = DWord, Notes = null)`

After adding groups, run `dotnet test src/Tests/Tests.csproj` so `DocsTests` regenerates `actions.include.md`.

---

## Tier 1 — recommended

### 1. Disable Windows Consumer Features  *(biggest gap for a debloater)* — ✅ DONE (opt-in)
Implemented as opt-in group `Consumer Features` (Id `ConsumerFeatures`, `IsDefault = false`) in Program_Groups.cs.
Stops Windows silently (re)installing promoted/suggested apps (Candy Crush, TikTok, etc.) — the exact
bloat WinDebloat spends its time removing. Today WinDebloat uninstalls apps but nothing stops them returning.

- Key: `HKLM\SOFTWARE\Policies\Microsoft\Windows\CloudContent`
- Value: `DisableWindowsConsumerFeatures` = `1` (DWORD), revert `0`
- Source: https://admx.help/?Category=Windows_10_2016&Policy=Microsoft.Policies.CloudContent::DisableWindowsConsumerFeatures
- Caveat (put in Notes): fully effective on Pro/Enterprise/Education; Microsoft has curtailed its effect on Home in recent builds.
- Suggested group: new `Consumer Features`, default `true`.

```csharp
new(
    "Consumer Features",
    true,
    new RegistryValueJob(
        RegistryHive.LocalMachine,
        @"SOFTWARE\Policies\Microsoft\Windows\CloudContent",
        "DisableWindowsConsumerFeatures",
        1,
        0,
        "DisableWindowsConsumerFeatures",
        Notes:
        """
        * Stops Windows silently installing promoted/suggested apps (e.g. Candy Crush, TikTok)
        * Fully effective on Pro/Enterprise/Education; effect on Home is limited in recent builds
        * [admx.help: DisableWindowsConsumerFeatures](https://admx.help/?Category=Windows_10_2016&Policy=Microsoft.Policies.CloudContent::DisableWindowsConsumerFeatures)
        """)),
```

### 2. Disable Recall (AI snapshot analysis)  *(most topical; not covered today)* — ✅ DONE (opt-in)
Implemented as opt-in group `Recall` (Id `Recall`, `IsDefault = false`), matching the non-default `Copilot` convention.
- Key: `HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI`
- Value: `DisableAIDataAnalysis` = `1` (DWORD), revert `0`
- Source: https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai#disableaidataanalysis
- Applies to Windows 11 24H2+ (KB5055627, build 26100.3915+). Current dev machine is 26200 → qualifies.
- ⚠️ NOTE: privacy.sexy ships this under an **outdated `WindowsCopilot` path**. Microsoft's official key is
  `WindowsAI` (verified on MS Learn). Use `WindowsAI`.
- Suggested group: new `Recall` (or fold into `Copilot`). Default is a convention call — see open question below.
- `DisableAIDataAnalysis` only stops snapshots — it does **not** stop the Recall processes. Verified on 28000: policy
  set, rebooted, `AIXHost.exe` (from `MicrosoftWindows.Client.AIX`, launched by sihost) and `aihost.exe` still start.
  Added `AllowRecallEnablement` = `0` (revert `1`) to the `Recall` group, which removes the Recall optional component
  (restart required). Still TODO: reboot and confirm whether both processes are gone.

```csharp
new(
    "Recall",
    false, // see open question re: default vs non-default for AI features
    new RegistryValueJob(
        RegistryHive.LocalMachine,
        @"SOFTWARE\Policies\Microsoft\Windows\WindowsAI",
        "DisableAIDataAnalysis",
        1,
        0,
        "DisableAIDataAnalysis",
        Notes:
        """
        * Disables saving snapshots for Windows Recall (AI screen-capture/analysis)
        * Official key is `WindowsAI` (not `WindowsCopilot`, which some tools use)
        * [Microsoft Learn: WindowsAI CSP - DisableAIDataAnalysis](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai#disableaidataanalysis)
        """)),
```

### 3. Strengthen the existing `Telemetry` group — ✅ DONE (default)
All five jobs added to the existing `Telemetry` group (which is `IsDefault = true`, so they run by default).
Every key/value below was verified against Microsoft's own ADMX shipped in `C:\Windows\PolicyDefinitions`
(`OSPolicy.admx`, `FeedbackNotifications.admx`) — enabled=`1` / disabled=`0` confirmed.

> Found while doing this: the pre-existing `Allow Telemetry` job wrote value name `"Allow Telemetry"` (with a
> space) and was a silent no-op. Now fixed, along with a cleanup job — see "Fixed bugs" at the bottom.

**Activity History / Timeline** — `HKLM\SOFTWARE\Policies\Microsoft\Windows\System`
- `EnableActivityFeed` = `0` (revert `1`)
- `PublishUserActivities` = `0` (revert `1`)
- `UploadUserActivities` = `0` (revert `1`)
- Source: https://admx.help/?Category=Windows_10_2016&Policy=Microsoft.Policies.OSPolicies::EnableActivityFeed

**Feedback nag prompts** — `HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection`
- `DoNotShowFeedbackNotifications` = `1` (revert `0`)
- Source: https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services#1816-feedback--diagnostics

**App-launch tracking ("most used apps")** — `HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced`
- `Start_TrackProgs` = `0` (revert `1`)
- Same `Explorer\Advanced` key WinDebloat already uses for FileExtensions/TaskView/etc.

```csharp
// add into the existing "Telemetry" group Jobs list:
new RegistryValueJob(
    RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\System",
    "EnableActivityFeed", 0, 1, "EnableActivityFeed"),
new RegistryValueJob(
    RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\System",
    "PublishUserActivities", 0, 1, "PublishUserActivities"),
new RegistryValueJob(
    RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\System",
    "UploadUserActivities", 0, 1, "UploadUserActivities"),
new RegistryValueJob(
    RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection",
    "DoNotShowFeedbackNotifications", 1, 0, "DoNotShowFeedbackNotifications"),
new RegistryValueJob(
    RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
    "Start_TrackProgs", 0, 1, "Start_TrackProgs"),
```

---

## Tier 2 — reasonable, extends existing groups

### 4. Disable Click to Do (Recall-adjacent AI) — ✅ DONE (opt-in)
Implemented as a second job in the opt-in `Recall` group.
- Key: `HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI`
- Value: `DisableClickToDo` = `1` (DWORD), revert `0`
- Source: https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai#disableclicktodo
- Pairs naturally with Recall/Copilot.

### 5. Suggested content in the Settings app
Extends the existing `Lock Screen Ads` group's ContentDeliveryManager usage.
- Key: `HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager`
- `SubscribedContent-338393Enabled` = `0` (revert `1`)
- `SubscribedContent-353694Enabled` = `0` (revert `1`)
- Source: privacy.sexy "Disable suggested content in Settings app" (admx.help / MS Learn RDS recommendations)

---

## Tier 3 — deliberately skipped

- **Location, Find My Device, Snap Layouts, mouse acceleration, Sticky Keys, Storage Sense, fast startup**
  (Win11Debloat includes these) — UX/feature *preferences*, not bloat or telemetry. Off-brand for WinDebloat
  and they invite "why did it change my mouse?" complaints.
- **Telemetry scheduled tasks** — ✅ DONE. Added a `DisableScheduledTaskJob` (Task Scheduler COM API,
  skips missing tasks, warns on access denied). Task choices were based on each task's own description on 26300.
  - `Telemetry` group (default): the three `\Microsoft\Windows\Application Experience` tasks that run
    `CompatTelRunner.exe` ("Microsoft Compatibility Telemetry"): `Microsoft Compatibility Appraiser` (older
    builds), `Microsoft Compatibility Appraiser Exp`, and `MareBackup`. Plus CEIP `Consolidator` and `UsbCeip`,
    `Autochk\Proxy`, `DiskDiagnostic\Microsoft-Windows-DiskDiagnosticDataCollector`, `Device Information\Device`
    and `Device User`, `Feedback\Siuf\DmClient` and `DmClientOnScenarioDownload`, and
    `Sustainability\SustainabilityTelemetry`.
  - Policies added to `Telemetry`, verified in `AppCompat.admx` / `ICM.admx`: `AITEnable` = `0`,
    `DisableInventory` = `1`, and `SQMClient\Windows\CEIPEnable` = `0`.
  - `Maps` group: `MapsToastTask`, `MapsUpdateTask`. `Xbox` group: `\Microsoft\XblGameSave\XblGameSaveTask`.
  - Note: on 26300 both appraiser tasks showed "never run", so `CompatTelRunner.exe` was started by something
    other than these tasks (probably Windows Update's upgrade check). Disabling the tasks may not stop it
    completely.
  - Optional `Error Reporting` group (Id `ErrorReporting`): `Windows Error Reporting\QueueReporting`, which uploads
    crash reports. Optional since it's a trade-off. Deliberately left alone: `PcaPatchDbTask` / `SdbinstMergeDbTask` (maintain compatibility-fix
    databases, so disabling could break older apps), `Flighting\FeatureConfig\UsageData*` (part of feature
    rollout), `StartupAppTask`, `Power Efficiency Diagnostics\AnalyzeSystem`, the Office tasks.

---

## Open question — group defaults

`default vs non-default` is a project-convention call:
- Consumer Features + Telemetry additions → clean defaults (pure anti-bloat/telemetry).
- Recall + Click to Do (AI) → `Copilot` is currently **non-default**; for consistency these AI items are
  probably non-default too. Decide before wiring in.

---

## Fixed bugs

- **`Allow Telemetry` value name had a stray space.** — ✅ FIXED
  The `Telemetry` group wrote registry value `"Allow Telemetry"` (with a space) under
  `HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection`, but `DataCollection.admx` declares it as
  `<enum id="AllowTelemetry" valueName="AllowTelemetry">` — no space. Windows only ever reads the exact
  declared name, so **the group's headline action silently did nothing**. `DiagTrack` was still disabled, so
  it wasn't a total no-op, but the `AllowTelemetry` policy never applied.

  **Shipped in 21 of 22 tags — `0.3.0` (2023-08-03, commit `4a46bb2`) through `1.14.0`**, i.e. ~2 years and
  including the current released version. Verified by inspecting `1.14.0:src/WinDebloat/Program_Groups.cs`.

  Fix applied:
  - `KeyName` changed to `AllowTelemetry`. The display `Name` stays `"Allow Telemetry"` (human-readable) since
    it is only used for console output and docs headings.
  - Added a `DeleteRegistryValueJob` type (`Jobs/DeleteRegistryValueJob.cs`), wired into `Program.HandleJob` /
    `Program.HandleRegistry` and `DocsTests.HandleJob`, plus a job in the `Telemetry` group that removes the
    stale `Allow Telemetry` value left behind on machines that ran 0.3.0–1.14.0. The handler uses `OpenSubKey`
    (never `CreateSubKey`) so it cannot create the key as a side effect, and is a no-op when already absent.
  - Covered by `RegistryTests.DeleteValue` and `RegistryTests.DeleteValueWithNonExistingParent`.

  > ⚠️ **STILL TODO: call this out in the release notes.** Users cannot discover this themselves — anyone who
  > ran 0.3.0–1.14.0 believed telemetry was disabled when it was not. Suggested wording: *"Fixed: the Telemetry
  > group wrote an incorrect registry value name and never actually disabled telemetry (affects 0.3.0–1.14.0).
  > Re-run WinDebloat to apply the fix; the stale value is cleaned up automatically."*

## Investigated & rejected

- **"Windows Update is committed to helping reduce carbon emissions" banner** — no durable registry toggle.
  Empirically tested on 26200: the only carbon/sustainability flag in the Update registry,
  `HKLM\...\WindowsUpdate\Orchestrator\Settings!LEGACYUOPROVIDERACTION_SUSTAINABLEDEFERRALALLOWED`, set to `0`
  + UsoSvc restart + Settings reopen → **banner persisted**. That value also lives in the Orchestrator's
  server-pushed config blob (refreshed ~daily), so it wouldn't be durable even if it worked. Banner is gated by
  online carbon-intensity data availability, not a local flag. Don't add a job for it.
