using System.Runtime.InteropServices;
using System.Text.Json;

public class MachineSession
{
    public DateTime MachineStart { get; set; }
    public DateTime? MachineEnd { get; set; }
    public DateTime? LastHeartbeatUpdate { get; set; }

}

public static class MachineInOut
{
    private static DateTime? _lastHeartbeatUpdateTime = null;


    public static List<MachineSession> LoadSessions()
    {
        try
        {
            string filePath = GetLogFilePath();
            if (!File.Exists(filePath))
                return new List<MachineSession>();

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<MachineSession>>(json) ?? new List<MachineSession>();
        }
        catch
        {
            return new List<MachineSession>();
        }
    }
    private static string GetLogFilePath()
    {

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            var exePath = AppContext.BaseDirectory;
            var projectRoot = Path.GetFullPath(Path.Combine(exePath, "..", "..", ".."));
            var helpersFolder = Path.Combine(projectRoot, "Helpers");
            return Path.Combine(helpersFolder, "MachineInOut.json");
        }
        else
        {
            var jsonFile = Path.Combine(AppContext.BaseDirectory, "Helpers", "MachineInOut.json");
            return jsonFile;
        }


    }


    public static void SaveSessions(List<MachineSession> sessions)
    {
        string filePath = GetLogFilePath();
        var json = JsonSerializer.Serialize(sessions, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

    public static void LogMachineStart()
    {
        var sessions = LoadSessions();

        var last = sessions.LastOrDefault();
        if (last != null && last.MachineEnd == null)
        {
            last.MachineEnd = DateTime.Now;
            Console.WriteLine("[LogMachineStart] Auto-closing previous unclosed session.");
        }

        sessions.Add(new MachineSession { MachineStart = DateTime.Now });
        SaveSessions(sessions);
    }


    public static void LogMachineEnd()
    {
        var sessions = LoadSessions();
        var last = sessions.LastOrDefault(s => s.MachineEnd == null);

        if (last != null)
        {
            last.MachineEnd = DateTime.Now;
            SaveSessions(sessions);
            Console.WriteLine($"[LogMachineEnd] Session ended at {last.MachineEnd}");
        }
    }

    public static void UpdateMachineEnd()
    {
        var sessions = LoadSessions();
        var last = sessions.LastOrDefault(s => s.MachineEnd == null);

        if (last == null)
        {
            Console.WriteLine("[UpdateMachineEnd] No open session to update. Please start the machine session first.");
            return;
        }

        if (last.LastHeartbeatUpdate == null || (DateTime.Now - last.LastHeartbeatUpdate.Value).TotalSeconds >= 25)
        {
            last.LastHeartbeatUpdate = DateTime.Now;
            SaveSessions(sessions);
            Console.WriteLine($"[UpdateMachineEnd] Heartbeat updated to {last.LastHeartbeatUpdate}");
        }
        else
        {
            Console.WriteLine($"[UpdateMachineEnd] Skipping heartbeat update. Time since last update: {(DateTime.Now - last.LastHeartbeatUpdate.Value).TotalSeconds}s");
        }
    }




}
