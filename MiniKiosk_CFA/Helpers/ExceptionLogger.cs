using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;

public static class ExceptionLogger
{
    private static readonly string LogFilePath = GetLogFilePath();

    public static async Task LogExceptionAsync(ExceptionModel exceptionEntry)
    {
        try
        {
            List<ExceptionModel> logs = new List<ExceptionModel>();

            if (File.Exists(LogFilePath))
            {
                var existingJson = await File.ReadAllTextAsync(LogFilePath);
                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    try
                    {
                        logs = JsonSerializer.Deserialize<List<ExceptionModel>>(existingJson) ?? new List<ExceptionModel>();
                    }
                    catch (JsonException)
                    {
                        // If corrupted or not an array, start fresh
                        logs = new List<ExceptionModel>();
                    }
                }
            }

            logs.Add(exceptionEntry); // append new log

            var newJson = JsonSerializer.Serialize(logs, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(LogFilePath, newJson);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Logging failed: {ex.Message}");
        }
    }


    private static string GetLogFilePath()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            var exePath = AppContext.BaseDirectory;
            var projectRoot = Path.GetFullPath(Path.Combine(exePath, "..", "..", ".."));
            var helpersFolder = Path.Combine(projectRoot, "Helpers");
            return Path.Combine(helpersFolder, "Error_Log.json");
        }
        else
        {
            var jsonFile = Path.Combine(AppContext.BaseDirectory, "Helpers", "Error_log.json");
            return jsonFile;
        }

    }


}
