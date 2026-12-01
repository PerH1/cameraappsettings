# Camera Profile Manager

Windows 11 utility for reading, saving, and restoring DirectShow webcam settings.

Run `Build.ps1` in PowerShell to build `Camera Profile Manager.exe`. Keep `Web Camera.json` beside the executable. It contains the supplied profile for USB camera 5843:E515, with Sharpness 100 and Exposure -7 in Auto mode.

- **Save Profile** captures the selected camera's current settings as JSON.
- **Load Profile** applies the selected file and verifies the settings by reading them back.
- **Auto Apply** reapplies the active profile when OBS starts. Closing the window keeps the app in the notification area. Launch with `--background` to start there.
- **Set OBS to 4K** updates camera sources in a selected OBS scene collection to 3840 × 2160 at 30 fps. Exit OBS first. The app creates a backup next to the scene collection.

Build output, local settings, and activity logs are excluded from Git.
