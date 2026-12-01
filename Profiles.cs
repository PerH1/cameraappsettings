using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

public sealed class Profile {
    public string CameraPath { get; set; }
    public Dictionary<string, Setting> Settings { get; set; }
}
sealed class ApplyResult {
    public readonly List<string> Lines = new List<string>();
    public int Verified;
    public int Changed;
    public int Total;
    public bool Complete { get { return Verified == Total; } }
    public string Summary { get { return String.Format("{0}/{1} verified, {2} written", Verified, Total, Changed); } }
}
static class Profiles {
    public static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CameraProfileManager");
    public static readonly string Active = Path.Combine(Folder, "active.json");
    public static readonly string Included = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Web Camera.json");
    static readonly JavaScriptSerializer Json = new JavaScriptSerializer();

    public static Profile Read(string file) {
        var p = Json.Deserialize<Profile>(File.ReadAllText(file));
        if (p == null || String.IsNullOrWhiteSpace(p.CameraPath) || p.Settings == null || p.Settings.Count == 0 ||
            p.Settings.Any(s => s.Value == null || !Camera.Controls.Any(c => c.Name == s.Key)))
            throw new InvalidDataException("Invalid camera profile.");
        if (p.CameraPath == "usb:5843:e515") {
            var matches = Camera.Devices().Where(ObsResolution.IsSupported).ToArray();
            if (matches.Length != 1)
                throw new InvalidOperationException("Connect exactly one Web Camera (5843:E515) to use the included profile.");
            p.CameraPath = matches[0].Path;
        }
        return p;
    }
    public static void Write(string file, Profile p) {
        string temporary = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try {
            var lines = p.Settings.Select(s => "    " + Json.Serialize(s.Key) + ": " + Json.Serialize(s.Value));
            File.WriteAllText(temporary, "{\n  \"CameraPath\": " + Json.Serialize(p.CameraPath) +
                ",\n  \"Settings\": {\n" + String.Join(",\n", lines) + "\n  }\n}\n");
            if (File.Exists(file)) File.Replace(temporary, file, null);
            else File.Move(temporary, file);
        } finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
    public static string Display(Control c, int value, int mode) {
        if (c.Api == Api.PowerLine) {
            switch (value) {
                case 0: return "Off";
                case 1: return "50 Hz";
                case 2: return "60 Hz";
                case 3: return "Auto";
            }
        }
        return value + (mode == 1 ? " (Auto)" : mode == 2 ? " (Manual)" : "");
    }
    public static Profile Capture(string path) {
        var p = new Profile { CameraPath = path, Settings = new Dictionary<string, Setting>() };
        using (var cam = new Camera(path)) {
            foreach (var c in Camera.Controls) {
                int value, mode;
                if (cam.Get(c, out value, out mode) >= 0)
                    p.Settings.Add(c.Name, new Setting { Value = value, Mode = mode });
            }
        }
        if (p.Settings.Count == 0) throw new InvalidOperationException("No camera settings could be read.");
        return p;
    }
    static bool Matches(Control c, Setting s, int value, int mode) {
        // Auto Exposure can report a different instantaneous value as the light changes.
        if (c.Api == Api.PowerLine) return s.Value == value;
        return s.Mode == mode && (mode == 1 || s.Value == value);
    }
    public static ApplyResult Apply(Profile p) {
        var result = new ApplyResult { Total = p.Settings.Count };
        using (var cam = new Camera(p.CameraPath)) {
            var errors = new Dictionary<string, string>();
            foreach (var c in Camera.Controls) {
                Setting s;
                if (!p.Settings.TryGetValue(c.Name, out s)) continue;
                int value, mode, min, max, step, def, caps;
                int hr = cam.Get(c, out value, out mode);
                if (hr >= 0 && Matches(c, s, value, mode)) continue;
                hr = cam.Range(c, out min, out max, out step, out def, out caps);
                if (hr < 0) errors[c.Name] = String.Format("GetRange failed (0x{0:X8})", hr);
                else if (s.Value < min || s.Value > max || (step > 0 && ((long)s.Value - min) % step != 0))
                    errors[c.Name] = "Requested value is outside the camera range";
                else if (c.Api != Api.PowerLine && ((s.Mode != 1 && s.Mode != 2) || (caps & s.Mode) == 0))
                    errors[c.Name] = "Requested mode is unavailable";
                else {
                    hr = cam.Set(c, s);
                    if (hr < 0) errors[c.Name] = String.Format("Set failed (0x{0:X8})", hr);
                    else result.Changed++;
                }
            }
            // Read every property after all writes to catch interacting camera controls.
            foreach (var c in Camera.Controls) {
                Setting s;
                if (!p.Settings.TryGetValue(c.Name, out s)) continue;
                int value, mode;
                int hr = cam.Get(c, out value, out mode);
                string error;
                if (errors.TryGetValue(c.Name, out error)) result.Lines.Add(c.Name + " | " + error);
                else if (hr < 0) result.Lines.Add(String.Format("{0} | Readback failed (0x{1:X8})", c.Name, hr));
                else if (!Matches(c, s, value, mode))
                    result.Lines.Add(c.Name + " | Expected " + Display(c, s.Value, s.Mode) + ", read " + Display(c, value, mode));
                else {
                    result.Verified++;
                    result.Lines.Add(c.Name + " | " + Display(c, value, mode) + " | verified");
                }
            }
        }
        return result;
    }
}

sealed class ObsMonitor {
    static readonly int[] Delays = { 5, 12, 22, 32 };
    readonly int session = Process.GetCurrentProcess().SessionId;
    readonly Stopwatch clock = Stopwatch.StartNew();
    int pid, attempt;
    long started;
    public void Reset() { pid = 0; }
    public void Tick(Func<Profile> load, Action<string> report) {
        int running = 0;
        foreach (Process process in Process.GetProcessesByName("obs64")) {
            using (process) {
                try { if (process.SessionId == session) running = Math.Max(running, process.Id); }
                catch (InvalidOperationException) { }
            }
        }
        if (pid != running) {
            pid = running;
            started = clock.ElapsedMilliseconds;
            attempt = 0;
        }
        if (pid == 0 || attempt >= Delays.Length || clock.ElapsedMilliseconds - started < Delays[attempt] * 1000) return;
        attempt++;
        try {
            var result = Profiles.Apply(load());
            report(String.Format("OBS {0} | attempt {1} | {2}\n{3}", pid, attempt, result.Summary, String.Join("\n", result.Lines)));
        } catch (Exception ex) { report(String.Format("OBS {0} | attempt {1} | {2}", pid, attempt, ex.Message)); }
    }
}


