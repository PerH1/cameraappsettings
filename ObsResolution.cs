using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

static class ObsResolution {
    public static bool IsSupported(Device device) {
        return device != null && device.Path.IndexOf("usb#vid_5843&pid_e515&", StringComparison.OrdinalIgnoreCase) >= 0;
    }
    public static int Configure(string file, Device device) {
        if (!IsSupported(device)) throw new InvalidOperationException("Select the 4K Web Camera (5843:E515).");
        foreach (Process process in Process.GetProcessesByName("obs64")) {
            using (process) {
                if (process.SessionId == Process.GetCurrentProcess().SessionId)
                    throw new InvalidOperationException("Exit OBS before saving its camera settings.");
            }
        }

        var json = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
        var collection = json.DeserializeObject(File.ReadAllText(file)) as Dictionary<string, object>;
        object rawSources;
        var sources = collection != null && collection.TryGetValue("sources", out rawSources) ? rawSources as object[] : null;
        if (sources == null) throw new InvalidDataException("This file is not an OBS scene collection.");

        int count = 0;
        foreach (var source in sources.OfType<Dictionary<string, object>>()) {
            object id, rawSettings, deviceId;
            if (!source.TryGetValue("id", out id) || !Object.Equals(id, "dshow_input") ||
                !source.TryGetValue("settings", out rawSettings)) continue;
            var settings = rawSettings as Dictionary<string, object>;
            if (settings == null || !settings.TryGetValue("video_device_id", out deviceId)) continue;
            var identifier = deviceId as string;
            int separator = identifier == null ? -1 : identifier.IndexOf(':');
            if (separator < 0 || !String.Equals(identifier.Substring(separator + 1), device.Path, StringComparison.OrdinalIgnoreCase)) continue;
            settings["res_type"] = 1;
            settings["resolution"] = "3840x2160";
            settings["last_resolution"] = "3840x2160";
            settings["frame_interval"] = 333333;
            // DirectShow exposes MJPEG as the available 4K format on this camera.
            settings.Remove("video_format");
            count++;
        }
        if (count == 0) throw new InvalidOperationException("The selected collection has no OBS source for this camera.");

        string suffix = Guid.NewGuid().ToString("N");
        string temporary = file + "." + suffix + ".tmp";
        try {
            File.WriteAllText(temporary, json.Serialize(collection));
            File.Replace(temporary, file, file + "." + suffix + ".bak");
        } finally { if (File.Exists(temporary)) File.Delete(temporary); }
        return count;
    }
}

