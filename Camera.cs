using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

[ComImport, Guid("29840822-5B84-11D0-BD3B-00A0C911CE86"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ICreateDevEnum {
    [PreserveSig] int CreateClassEnumerator(ref Guid category, out IEnumMoniker devices, int flags);
}
[ComImport, Guid("55272A00-42CB-11CE-8135-00AA004BB851"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IPropertyBag {
    [PreserveSig] int Read([MarshalAs(UnmanagedType.LPWStr)] string name, [MarshalAs(UnmanagedType.Struct)] out object value, IntPtr log);
}
[ComImport, Guid("C6E13360-30AC-11D0-A18C-00A0C9118956"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAMVideoProcAmp {
    [PreserveSig] int GetRange(int id, out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int Set(int id, int value, int flags);
    [PreserveSig] int Get(int id, out int value, out int flags);
}
[ComImport, Guid("C6E13370-30AC-11D0-A18C-00A0C9118956"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAMCameraControl {
    [PreserveSig] int GetRange(int id, out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int Set(int id, int value, int flags);
    [PreserveSig] int Get(int id, out int value, out int flags);
}
[ComImport, Guid("28F54685-06FD-11D2-B27A-00A0C9223196"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IKsControl {
    [PreserveSig] int KsProperty([In] byte[] property, int propertyLength, [In, Out] byte[] data, int length, out int returned);
}
[ComImport, Guid("720D4AC0-7533-11D0-A5D6-28DB04C10000"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IKsTopologyInfo {
    [PreserveSig] int GetNumCategories(out int count);
    [PreserveSig] int GetCategory(int index, out Guid category);
    [PreserveSig] int GetNumConnections(out int count);
    [PreserveSig] int GetConnectionInfo(int index, IntPtr connection);
    [PreserveSig] int GetNodeName(int index, IntPtr name, int size, out int needed);
    [PreserveSig] int GetNumNodes(out int count);
    [PreserveSig] int GetNodeType(int index, out Guid type);
    [PreserveSig] int CreateNodeInstance(int index, ref Guid iid, [MarshalAs(UnmanagedType.IUnknown)] out object node);
}
[ComImport, Guid("4050560E-42A7-413A-85C2-09269A2D0F44"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IVideoProcAmp {
    [PreserveSig] int get_BacklightCompensation(out int value, out int flags);
    [PreserveSig] int put_BacklightCompensation(int value, int flags);
    [PreserveSig] int getRange_BacklightCompensation(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_Brightness(out int value, out int flags);
    [PreserveSig] int put_Brightness(int value, int flags);
    [PreserveSig] int getRange_Brightness(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_ColorEnable(out int value, out int flags);
    [PreserveSig] int put_ColorEnable(int value, int flags);
    [PreserveSig] int getRange_ColorEnable(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_Contrast(out int value, out int flags);
    [PreserveSig] int put_Contrast(int value, int flags);
    [PreserveSig] int getRange_Contrast(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_Gamma(out int value, out int flags);
    [PreserveSig] int put_Gamma(int value, int flags);
    [PreserveSig] int getRange_Gamma(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_Saturation(out int value, out int flags);
    [PreserveSig] int put_Saturation(int value, int flags);
    [PreserveSig] int getRange_Saturation(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_Sharpness(out int value, out int flags);
    [PreserveSig] int put_Sharpness(int value, int flags);
    [PreserveSig] int getRange_Sharpness(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_WhiteBalance(out int value, out int flags);
    [PreserveSig] int put_WhiteBalance(int value, int flags);
    [PreserveSig] int getRange_WhiteBalance(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_Gain(out int value, out int flags);
    [PreserveSig] int put_Gain(int value, int flags);
    [PreserveSig] int getRange_Gain(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_Hue(out int value, out int flags);
    [PreserveSig] int put_Hue(int value, int flags);
    [PreserveSig] int getRange_Hue(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_DigitalMultiplier(out int value, out int flags);
    [PreserveSig] int put_DigitalMultiplier(int value, int flags);
    [PreserveSig] int getRange_DigitalMultiplier(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_PowerlineFrequency(out int value, out int flags);
    [PreserveSig] int put_PowerlineFrequency(int value, int flags);
    [PreserveSig] int getRange_PowerlineFrequency(out int min, out int max, out int step, out int def, out int caps);
    [PreserveSig] int get_WhiteBalanceComponent(out int value, out int flags);
    [PreserveSig] int put_WhiteBalanceComponent(int value, int flags);
    [PreserveSig] int getRange_WhiteBalanceComponent(out int min, out int max, out int step, out int def, out int caps);
}
sealed class Device {
    public string Name, Path;
    public override string ToString() { return Name; }
}
enum Api { VideoProcAmp, CameraControl, PowerLine }
sealed class Control {
    public readonly string Name;
    public readonly Api Api;
    public readonly int Id;
    public Control(string name, Api api, int id) { Name = name; Api = api; Id = id; }
}
public sealed class Setting {
    public int Value { get; set; }
    public int Mode { get; set; }
}
sealed class Camera : IDisposable {
    static readonly Guid Category = new Guid("860BB310-5D01-11D0-BD3B-00A0C911CE86");
    public static readonly Control[] Controls = {
        new Control("Brightness",Api.VideoProcAmp,0), new Control("Contrast",Api.VideoProcAmp,1),
        new Control("Saturation",Api.VideoProcAmp,3), new Control("Sharpness",Api.VideoProcAmp,4),
        new Control("Gamma",Api.VideoProcAmp,5), new Control("White Balance",Api.VideoProcAmp,7),
        new Control("Backlight Compensation",Api.VideoProcAmp,8), new Control("Gain",Api.VideoProcAmp,9),
        new Control("Anti Flicker",Api.PowerLine,13), new Control("Focus",Api.CameraControl,6),
        new Control("Exposure",Api.CameraControl,4)
    };
    object filter;
    readonly IAMVideoProcAmp video;
    readonly IAMCameraControl camera;
    readonly IKsControl ks;
    IVideoProcAmp processing;
    public string Interfaces { get { return String.Format("IAMVideoProcAmp={0}, IAMCameraControl={1}, IKsControl={2}", video != null, camera != null, ks != null); } }

    static void Release(object value) { if (value != null) Marshal.ReleaseComObject(value); }
    static string Read(IPropertyBag bag, string key) {
        object value;
        return bag.Read(key, out value, IntPtr.Zero) >= 0 ? value as string : null;
    }
    static void Enumerate(Func<Device, IMoniker, bool> visit) {
        var factory = (ICreateDevEnum)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("62BE5D10-60EB-11D0-BD3B-00A0C911CE86")));
        IEnumMoniker list = null;
        try {
            Guid category = Category;
            Marshal.ThrowExceptionForHR(factory.CreateClassEnumerator(ref category, out list, 0));
            if (list == null) return;
            var slot = new IMoniker[1];
            while (list.Next(1, slot, IntPtr.Zero) == 0) {
                var moniker = slot[0];
                object storage = null;
                try {
                    Guid iid = typeof(IPropertyBag).GUID;
                    moniker.BindToStorage(null, null, ref iid, out storage);
                    var bag = (IPropertyBag)storage;
                    string path = Read(bag, "DevicePath");
                    if (path == null) moniker.GetDisplayName(null, null, out path);
                    if (visit(new Device { Name = Read(bag, "FriendlyName") ?? path, Path = path }, moniker)) break;
                } finally { Release(storage); Release(moniker); }
            }
        } finally { Release(list); Release(factory); }
    }
    public static List<Device> Devices() {
        var devices = new List<Device>();
        Enumerate((device, moniker) => { devices.Add(device); return false; });
        return devices;
    }
    public Camera(string path) {
        Enumerate((device, moniker) => {
            if (!String.Equals(device.Path, path, StringComparison.OrdinalIgnoreCase)) return false;
            Guid iid = new Guid("56A86895-0AD4-11CE-B03A-0020AF0BA770");
            moniker.BindToObject(null, null, ref iid, out filter);
            return true;
        });
        if (filter == null) throw new InvalidOperationException("Camera disconnected.");
        video = filter as IAMVideoProcAmp;
        camera = filter as IAMCameraControl;
        ks = filter as IKsControl;
        int count;
        var topology = filter as IKsTopologyInfo;
        if (topology != null && topology.GetNumNodes(out count) >= 0) {
            var iid = typeof(IVideoProcAmp).GUID;
            for (int i = 0; i < count; i++) {
                object node;
                if (topology.CreateNodeInstance(i, ref iid, out node) < 0 || node == null) continue;
                var candidate = (IVideoProcAmp)node;
                int value, mode;
                if (candidate.get_PowerlineFrequency(out value, out mode) >= 0) {
                    processing = candidate;
                    break;
                }
                Release(node);
            }
        }
    }

    const int Unsupported = unchecked((int)0x80004002);
    public int Range(Control c, out int min, out int max, out int step, out int def, out int caps) {
        min = max = step = def = caps = 0;
        if (c.Api == Api.PowerLine && processing != null) return processing.getRange_PowerlineFrequency(out min, out max, out step, out def, out caps);
        if (c.Api == Api.VideoProcAmp && video != null) return video.GetRange(c.Id, out min, out max, out step, out def, out caps);
        if (c.Api == Api.CameraControl && camera != null) return camera.GetRange(c.Id, out min, out max, out step, out def, out caps);
        return Unsupported;
    }
    public int Get(Control c, out int value, out int mode) {
        value = mode = 0;
        if (c.Api == Api.VideoProcAmp && video != null) return video.Get(c.Id, out value, out mode);
        if (c.Api == Api.CameraControl && camera != null) return camera.Get(c.Id, out value, out mode);
        if (c.Api == Api.PowerLine && processing != null) return processing.get_PowerlineFrequency(out value, out mode);
        return Unsupported;
    }
    public int Set(Control c, Setting s) {
        if (c.Api == Api.VideoProcAmp && video != null) return video.Set(c.Id, s.Value, s.Mode);
        if (c.Api == Api.CameraControl && camera != null) return camera.Set(c.Id, s.Value, s.Mode);
        if (c.Api == Api.PowerLine && processing != null) return processing.put_PowerlineFrequency(s.Value, s.Mode);
        return Unsupported;
    }
    public void Dispose() { Release(processing); processing = null; Release(filter); filter = null; }
}


