using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

static class Program {
    [STAThread] static void Main(string[] args) {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        bool first;
        using (var mutex = new Mutex(true, "Local\\CameraProfileManager", out first)) {
            if (!first) { MessageBox.Show("Camera Profile Manager is already running. Open it from the notification area."); return; }
            Application.Run(new Manager(Array.IndexOf(args, "--background") >= 0));
        }
    }
}

sealed class Manager : Form {
    readonly ComboBox devices = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    readonly ListView values = new ListView { View = View.Details, FullRowSelect = true, Dock = DockStyle.Fill };
    readonly TextBox status = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };
    readonly CheckBox automatic = new CheckBox { Text = "Auto Apply", AutoSize = true, Margin = new Padding(12, 9, 0, 0) };
    readonly System.Windows.Forms.Timer monitor = new System.Windows.Forms.Timer { Interval = 2000 };
    readonly ObsMonitor obs = new ObsMonitor();
    readonly NotifyIcon tray;
    readonly string autoFlag = Path.Combine(Profiles.Folder, "auto.enabled");
    bool refreshing, exiting, startHidden;
    Device Selected { get { return devices.SelectedItem as Device; } }

    public Manager(bool background) {
        Text = "Camera Profile Manager";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(740, 590);
        MinimumSize = new Size(640, 500);
        StartPosition = FormStartPosition.CenterScreen;
        startHidden = background;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), ColumnCount = 1, RowCount = 4 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 37));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 62));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
        layout.Controls.Add(devices, 0, 0);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        actions.Controls.Add(ButtonFor("Save Profile", Save));
        actions.Controls.Add(ButtonFor("Load Profile", LoadProfile));
        actions.Controls.Add(ButtonFor("Refresh", RefreshDevices));
        actions.Controls.Add(ButtonFor("Set OBS to 4K", SetObsResolution));
        actions.Controls.Add(automatic);
        layout.Controls.Add(actions, 0, 1);
        values.Columns.Add("Setting", 200);
        values.Columns.Add("Current", 165);
        values.Columns.Add("Range / Step", 175);
        values.Columns.Add("Default", 125);
        layout.Controls.Add(values, 0, 2);
        layout.Controls.Add(status, 0, 3);
        Controls.Add(layout);

        var menu = new ContextMenuStrip();
        menu.Items.Add("Open", null, (s, e) => ShowWindow());
        menu.Items.Add("Exit", null, (s, e) => { exiting = true; Close(); });
        tray = new NotifyIcon { Text = Text, Icon = SystemIcons.Application, ContextMenuStrip = menu, Visible = true };
        tray.DoubleClick += (s, e) => ShowWindow();
        devices.SelectedIndexChanged += (s, e) => { if (!refreshing) Safe(Inspect); };
        monitor.Tick += (s, e) => obs.Tick(ActiveProfile, Report);
        automatic.Checked = File.Exists(autoFlag);
        automatic.CheckedChanged += (s, e) => Safe(UpdateAutomatic);
        if (automatic.Checked) monitor.Start();
        Shown += (s, e) => {
            if (startHidden) { Hide(); startHidden = false; }
            else Safe(RefreshDevices);
        };
        FormClosing += (s, e) => {
            if (!exiting && e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); }
        };
        FormClosed += (s, e) => { monitor.Dispose(); tray.Dispose(); menu.Dispose(); };
    }
    Button ButtonFor(string caption, Action action) {
        var button = new Button { Text = caption, AutoSize = true, Height = 32, Padding = new Padding(6, 0, 6, 0) };
        button.Click += (s, e) => Safe(action);
        return button;
    }
    void ShowWindow() { Show(); WindowState = FormWindowState.Normal; Activate(); Safe(RefreshDevices); }
    void Safe(Action action) {
        try { action(); }
        catch (Exception ex) { Report(ex.Message); }
    }
    void Report(string message) {
        string entry = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + message;
        status.Text = entry.Replace("\n", Environment.NewLine);
        try {
            Directory.CreateDirectory(Profiles.Folder);
            string log = Path.Combine(Profiles.Folder, "activity.log");
            if (File.Exists(log) && new FileInfo(log).Length > 262144) File.Delete(log);
            File.AppendAllText(log, entry + Environment.NewLine);
        } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }
    void RefreshDevices() {
        var found = Camera.Devices();
        string path = Selected == null ? null : Selected.Path;
        if (path == null && (File.Exists(Profiles.Active) || File.Exists(Profiles.Included)))
            path = ActiveProfile().CameraPath;
        refreshing = true;
        try {
            devices.Items.Clear();
            devices.Items.AddRange(found.Cast<object>().ToArray());
            devices.SelectedItem = found.FirstOrDefault(d => String.Equals(d.Path, path, StringComparison.OrdinalIgnoreCase));
            if (devices.SelectedIndex < 0 && found.Count > 0) devices.SelectedIndex = 0;
        } finally { refreshing = false; }
        Inspect();
    }
    void Inspect() {
        values.Items.Clear();
        if (Selected == null) { Report("No DirectShow camera found. Connect a camera and click Refresh."); return; }
        using (var cam = new Camera(Selected.Path)) {
            foreach (var c in Camera.Controls) {
                int value, mode, min, max, step, def, caps;
                int hr = cam.Get(c, out value, out mode);
                int range = cam.Range(c, out min, out max, out step, out def, out caps);
                values.Items.Add(new ListViewItem(new[] {
                    c.Name, hr >= 0 ? Profiles.Display(c, value, mode) : String.Format("Unavailable (0x{0:X8})", hr),
                    range >= 0 ? Profiles.Display(c, min, 0) + " to " + Profiles.Display(c, max, 0) + " / " + step : "",
                    range >= 0 ? Profiles.Display(c, def, 0) : ""
                }));
            }
            Report(Selected.Path + "\n" + cam.Interfaces);
        }
    }
    static Profile ActiveProfile() { return Profiles.Read(File.Exists(Profiles.Active) ? Profiles.Active : Profiles.Included); }
    void Save() {
        if (Selected == null) throw new InvalidOperationException("Select a camera first.");
        using (var dialog = new SaveFileDialog { Filter = "Camera profiles (*.json)|*.json", FileName = "Camera Profile.json" }) {
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            var profile = Profiles.Capture(Selected.Path);
            Profiles.Write(dialog.FileName, profile);
            ActivateProfile(profile);
            Report(String.Format("Saved {0} settings to {1}", profile.Settings.Count, dialog.FileName));
        }
    }
    void LoadProfile() {
        using (var dialog = new OpenFileDialog { Filter = "Camera profiles (*.json)|*.json", InitialDirectory = AppDomain.CurrentDomain.BaseDirectory }) {
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            var profile = Profiles.Read(dialog.FileName);
            ActivateProfile(profile);
            var result = Profiles.Apply(profile);
            RefreshDevices();
            Report(result.Summary + "\n" + String.Join("\n", result.Lines));
        }
    }
    void SetObsResolution() {
        var device = Selected;
        if (!ObsResolution.IsSupported(device)) throw new InvalidOperationException("Select the 4K Web Camera (5843:E515).");
        string scenes = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "obs-studio", "basic", "scenes");
        using (var dialog = new OpenFileDialog {
            Title = "Select the OBS scene collection to set to 4K",
            Filter = "OBS scene collections (*.json)|*.json",
            InitialDirectory = scenes
        }) {
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            int count = ObsResolution.Configure(dialog.FileName, device);
            Report(String.Format("4K UHD / 30 fps saved for {0} camera source(s). Start OBS to use it. A backup is beside the scene collection.", count));
        }
    }

    void ActivateProfile(Profile profile) {
        Directory.CreateDirectory(Profiles.Folder);
        Profiles.Write(Profiles.Active, profile);
        obs.Reset();
    }
    void UpdateAutomatic() {
        if (!automatic.Checked) {
            monitor.Stop();
            File.Delete(autoFlag);
            Report("Auto Apply is off.");
            return;
        }
        try {
            ActiveProfile();
            Directory.CreateDirectory(Profiles.Folder);
            File.WriteAllText(autoFlag, "");
            obs.Reset();
            monitor.Start();
            Report("Auto Apply is on. The app can stay open in the notification area.");
        } catch {
            automatic.Checked = false;
            throw;
        }
    }
}

