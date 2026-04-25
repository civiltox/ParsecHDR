using System;
using System.Diagnostics;
using System.Linq;
using System.Management;

namespace ParsecHDR;

static class ParsecDetector
{
    private const ushort ParsecStreamPort = 22122;

    public static bool IsParsecConnected()
    {
        var parsecPids = Process.GetProcesses()
            .Where(p => p.ProcessName.Contains("parsec", StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Id)
            .ToList();

        if (parsecPids.Count == 0)
        {
            Logger.Debug("ParsecDetector: no Parsec processes found");
            return false;
        }

        bool connected = HasWmiUdpEndpointOnPort(parsecPids, ParsecStreamPort);
        Logger.Debug($"ParsecDetector: {(connected ? "connected" : "idle")}");
        return connected;
    }

    private static bool HasWmiUdpEndpointOnPort(System.Collections.Generic.List<int> pids, ushort port)
    {
        try
        {
            var scope = new ManagementScope(@"\\.\root\StandardCimv2");
            var query = new ObjectQuery($"SELECT OwningProcess, LocalAddress, LocalPort FROM MSFT_NetUDPEndpoint WHERE LocalPort = {port}");
            using var searcher = new ManagementObjectSearcher(scope, query);
            foreach (ManagementObject obj in searcher.Get())
            {
                try
                {
                    uint owningPid = (uint)obj["OwningProcess"];
                    if (pids.Contains((int)owningPid))
                    {
                        string addr = (string)obj["LocalAddress"];
                        Logger.Debug($"  UDP [{owningPid}] {addr}:{port}");
                        return true;
                    }
                }
                catch { }
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"HasWmiUdpEndpointOnPort: {ex.Message}");
        }
        return false;
    }
}
