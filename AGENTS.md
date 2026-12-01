# Camera Profile Manager

Windows 11 x64 WinForms app for reading and restoring DirectShow webcam settings. It builds with the Windows .NET Framework C# compiler, with no NuGet dependencies.

## Files and entry points

| File | Responsibility |
| --- | --- |
| `Build.ps1` | Builds the x64 GUI executable. Run from PowerShell. |
| `Program.cs` | WinForms entry point, device list, current values, JSON dialogs, tray icon and Auto Apply timer. The `--background` flag starts in the tray. |
| `Camera.cs` | DirectShow moniker enumeration and capture filter binding. It uses `IAMVideoProcAmp` for image controls, `IAMCameraControl` for focus and exposure, and the UVC processing node's `IVideoProcAmp` for anti-flicker. |
| `Profiles.cs` | JSON loading and atomic writes, snapshots, range checks, applying settings, readback and OBS process detection. |
| `ObsResolution.cs` | Updates sources for the selected camera in an OBS scene collection. It requires OBS to be closed and backs up the collection before replacement. |
| `Web Camera.json` | Included profile for USB VID/PID 5843:E515. Sharpness is 100. Exposure was captured at -7 in Auto mode. |

## Runtime behavior

- Keep the included JSON beside the executable. Its portable identifier resolves to exactly one connected 5843:E515 camera. User-saved profiles contain the complete DirectShow device path.
- Runtime state lives in `%LOCALAPPDATA%\CameraProfileManager`. The current profile is `active.json`, the toggle is `auto.enabled` and verification details are in `activity.log`.
- Auto Apply checks for `obs64` in the same Windows session every two seconds. It runs checks 5, 12, 22 and 32 seconds after detecting a new PID. It writes only settings that differ and reads all profile controls back. Automatic controls are verified by mode because their live values can vary.
- Anti-flicker values use the UVC numbers 0 for Off, 1 for 50 Hz and 2 for 60 Hz. The camera reports its range through its processing node.
- The 4K action edits only matching `dshow_input` sources in the chosen collection. It requests 3840 × 2160 at 30 fps. This camera negotiates MJPEG at that resolution. OBS recording and output settings are independent of the capture source.

## Verify a change

1. Run `.\Build.ps1` and open the new executable. Select Web Camera and check the reported values and ranges.
2. Load `Web Camera.json` and check for 11/11 verified, with Sharpness 100.
3. Enable Auto Apply, close and reopen OBS with the camera source active, and confirm the new OBS PID and verification results in `activity.log`.
4. To test 4K, use a copy of an OBS scene collection with the matching camera. Exit OBS, apply the 4K action, reopen OBS and check the source log for 3840 × 2160, 30 fps and MJPEG.

Keep EXEs, runtime state, machine-specific profiles, OBS scene files and logs out of the repository.
