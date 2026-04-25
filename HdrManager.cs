using System;
using System.Runtime.InteropServices;

namespace ParsecHDR;

static class HdrManager
{
    public static bool IsHdrEnabled()
    {
        var paths = GetAllPaths();
        if (paths == null || paths.Length == 0) return false;

        foreach (var path in paths)
        {
            try
            {
                var info = new DISPLAYCONFIG_GET_ADVANCED_COLOR_INFO
                {
                    header = new DISPLAYCONFIG_DEVICE_INFO_HEADER
                    {
                        type = 9,
                        size = (uint)Marshal.SizeOf<DISPLAYCONFIG_GET_ADVANCED_COLOR_INFO>(),
                        adapterId = path.targetInfo.adapterId,
                        id = path.targetInfo.id
                    }
                };

                if (DisplayConfigGetDeviceInfo(ref info) != 0) continue;
                return (info.value & 0x2) != 0;
            }
            catch { }
        }
        return false;
    }

    public static void SetHdr(bool enable)
    {
        var paths = GetAllPaths();
        if (paths == null) return;

        foreach (var path in paths)
        {
            try
            {
                var state = new DISPLAYCONFIG_SET_ADVANCED_COLOR_STATE
                {
                    header = new DISPLAYCONFIG_DEVICE_INFO_HEADER
                    {
                        type = 10,
                        size = (uint)Marshal.SizeOf<DISPLAYCONFIG_SET_ADVANCED_COLOR_STATE>(),
                        adapterId = path.targetInfo.adapterId,
                        id = path.targetInfo.id
                    },
                    enableAdvancedColor = enable ? 1u : 0u
                };

                int result = DisplayConfigSetDeviceInfo(ref state);
                if (result == 0) return;
            }
            catch { }
        }
    }

    private static DISPLAYCONFIG_PATH_INFO[]? GetAllPaths()
    {
        uint pathCount = 0, modeCount = 0;
        if (GetDisplayConfigBufferSizes(2, ref pathCount, ref modeCount) != 0) return null;

        var paths = new DISPLAYCONFIG_PATH_INFO[pathCount];
        var modes = new DISPLAYCONFIG_MODE_INFO[modeCount];
        uint pc = pathCount, mc = modeCount;

        GCHandle p = GCHandle.Alloc(paths, GCHandleType.Pinned);
        GCHandle m = GCHandle.Alloc(modes, GCHandleType.Pinned);
        try
        {
            if (QueryDisplayConfig(2, ref pc, p.AddrOfPinnedObject(), ref mc, m.AddrOfPinnedObject(), IntPtr.Zero) != 0)
                return null;
        }
        finally { p.Free(); m.Free(); }

        Array.Resize(ref paths, (int)pc);
        return paths;
    }

    [DllImport("user32.dll")]
    private static extern int GetDisplayConfigBufferSizes(uint flags, ref uint numPathArrayElements, ref uint numModeInfoArrayElements);

    [DllImport("user32.dll")]
    private static extern int QueryDisplayConfig(uint flags, ref uint numPathArrayElements,
        IntPtr pathArray, ref uint numModeInfoArrayElements,
        IntPtr modeInfoArray, IntPtr currentTopologyId);

    [DllImport("user32.dll")]
    private static extern int DisplayConfigGetDeviceInfo(ref DISPLAYCONFIG_GET_ADVANCED_COLOR_INFO deviceInfo);

    [DllImport("user32.dll")]
    private static extern int DisplayConfigSetDeviceInfo(ref DISPLAYCONFIG_SET_ADVANCED_COLOR_STATE deviceInfo);

    [StructLayout(LayoutKind.Sequential, Size = 8)]  private struct LUID { public uint LowPart; public int HighPart; }
    [StructLayout(LayoutKind.Sequential, Size = 68)] private struct DISPLAYCONFIG_PATH_INFO { public DISPLAYCONFIG_PATH_SOURCE_INFO sourceInfo; public DISPLAYCONFIG_PATH_TARGET_INFO targetInfo; public uint flags; }
    [StructLayout(LayoutKind.Sequential, Size = 20)] private struct DISPLAYCONFIG_PATH_SOURCE_INFO { public LUID adapterId; public uint id; public uint modeInfoIdx; public uint statusFlags; }
    [StructLayout(LayoutKind.Sequential, Size = 44)] private struct DISPLAYCONFIG_PATH_TARGET_INFO { public LUID adapterId; public uint id; public uint outputTechnology; public uint rotation; public uint scaling; public DISPLAYCONFIG_RATIONAL refreshRate; public uint scanLineOrdering; public uint targetAvailable; public uint statusFlags; }
    [StructLayout(LayoutKind.Sequential, Size = 8)]  private struct DISPLAYCONFIG_RATIONAL { public uint Numerator; public uint Denominator; }
    [StructLayout(LayoutKind.Sequential, Size = 64)] private struct DISPLAYCONFIG_MODE_INFO { public uint infoType; public uint id; public LUID adapterId; public DISPLAYCONFIG_MODE_INFO_UNION modeInfo; }
    [StructLayout(LayoutKind.Explicit, Size = 48)]   private struct DISPLAYCONFIG_MODE_INFO_UNION { [FieldOffset(0)] public DISPLAYCONFIG_TARGET_MODE targetMode; [FieldOffset(0)] public DISPLAYCONFIG_SOURCE_MODE sourceMode; [FieldOffset(0)] public DISPLAYCONFIG_DESKTOP_IMAGE_INFO desktopImageInfo; }
    [StructLayout(LayoutKind.Sequential, Size = 48)] private struct DISPLAYCONFIG_TARGET_MODE { public DISPLAYCONFIG_VIDEO_SIGNAL_INFO targetVideoSignalInfo; }
    [StructLayout(LayoutKind.Sequential, Size = 48)] private struct DISPLAYCONFIG_VIDEO_SIGNAL_INFO { public ulong pixelRate; public DISPLAYCONFIG_RATIONAL hSyncFreq; public DISPLAYCONFIG_RATIONAL vSyncFreq; public DISPLAYCONFIG_2DREGION activeSize; public DISPLAYCONFIG_2DREGION totalSize; public uint videoStandard; public uint scanLineOrdering; }
    [StructLayout(LayoutKind.Sequential, Size = 8)]  private struct DISPLAYCONFIG_2DREGION { public uint cx; public uint cy; }
    [StructLayout(LayoutKind.Sequential, Size = 20)] private struct DISPLAYCONFIG_SOURCE_MODE { public uint width; public uint height; public uint pixelFormat; public POINTL position; }
    [StructLayout(LayoutKind.Sequential, Size = 8)]  private struct POINTL { public int x; public int y; }
    [StructLayout(LayoutKind.Sequential, Size = 40)] private struct DISPLAYCONFIG_DESKTOP_IMAGE_INFO { public POINTL PathSourceSize; public RECTL DesktopImageRegion; public RECTL DesktopImageClip; }
    [StructLayout(LayoutKind.Sequential, Size = 16)] private struct RECTL { public int left; public int top; public int right; public int bottom; }
    [StructLayout(LayoutKind.Sequential, Size = 20)] private struct DISPLAYCONFIG_DEVICE_INFO_HEADER { public uint type; public uint size; public LUID adapterId; public uint id; }
    [StructLayout(LayoutKind.Sequential, Size = 32)] private struct DISPLAYCONFIG_GET_ADVANCED_COLOR_INFO { public DISPLAYCONFIG_DEVICE_INFO_HEADER header; public uint colorEncoding; public uint bitsPerColorChannel; public uint value; }
    [StructLayout(LayoutKind.Sequential, Size = 24)] private struct DISPLAYCONFIG_SET_ADVANCED_COLOR_STATE { public DISPLAYCONFIG_DEVICE_INFO_HEADER header; public uint enableAdvancedColor; }
}
