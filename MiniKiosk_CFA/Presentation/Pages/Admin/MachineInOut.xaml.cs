using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.Json;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;


namespace MiniKiosk_CFA.Presentation.Pages.Admin;

public sealed partial class MachineInOut : Page
{
    private readonly List<UsageModel> Exceptions = new();

    #region Constructor
    public MachineInOut()
    {
        this.InitializeComponent();
        LoadExceptionsAsync();
    }
    #endregion

    #region Button
    private void ArrowImage_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.MainPage));
    }
    private void AdminImage_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.AdminHomePage));
    }
    #endregion


    #region Function to Show PopUp
    private async Task ShowMessage(string title, string message)
    {
        var dialog = new ContentDialog
        {
            Title = title,
            Content = message,
            CloseButtonText = "OK",
            XamlRoot = this.XamlRoot // Important for Uno (especially WebAssembly)
        };

        await dialog.ShowAsync();
    }
    #endregion

    #region Function to Load Data From File
    private async void LoadExceptionsAsync()
    {
        try
        {
            string logPath = GetLogFilePath();

            if (File.Exists(logPath))
            {
                var json = await File.ReadAllTextAsync(logPath);

                var logs = JsonSerializer.Deserialize<List<UsageModel>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (logs != null)
                {
                    logs.Reverse(); // Newest first
                    foreach (var log in logs)
                    {
                        Exceptions.Add(log);
                    }
                    ExceptionListView.ItemsSource = Exceptions;
                }
            }
            else
            {
                // Optional: show message if file not found
            }
        }
        catch (Exception ex)
        {
            ShowMessage("Failed to load File", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Admin Module MachineInOut page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
        }
    }
    #endregion

    #region Function to Get File Path
    private string GetLogFilePath()
    {
        try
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
        catch (Exception ex) {

             ShowMessage("File Path Error", ex.Message);

            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Admin Module MachineInOut Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
            return null;
        }
    }
    #endregion
}
