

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
using MiniKiosk_CFA.Models;
using Windows.Foundation;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation.Collections;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace MiniKiosk_CFA.Presentation.Pages.Admin;
/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class ExceptionLog : Page
{
    private readonly List<ExceptionModel> Exceptions = new();


    public ExceptionLog()
    {
        this.InitializeComponent();
        LoadExceptionsAsync();

    }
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

    #region Function to load Data from File
    private async void LoadExceptionsAsync()
    {
        try
        {
            string logPath = GetLogFilePath();

            if (File.Exists(logPath))
            {
                var json = await File.ReadAllTextAsync(logPath);

                var logs = JsonSerializer.Deserialize<List<ExceptionModel>>(json, new JsonSerializerOptions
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
                await ShowMessage("JSON Data", "File Doesn't Exist");

            }
        }
        catch (Exception ex)
        {
            await ShowMessage("Failed to Get Data from File", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Admin Module Exception Log Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);


        }
    }

    private string GetLogFilePath()
    {
        try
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
                var jsonFile = Path.Combine(AppContext.BaseDirectory, "Helpers", "Error_Log.json");
                return jsonFile;
            }
        }
        catch(Exception ex)
        {
            ShowMessage("Failed to Get Data from File", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Admin Module Exception Log Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
            return null;
        }
    }

    #endregion

    #region Buttons
    private void HomeImage_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.GuestHomePage));
    }
    private void ArrowImage_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.MainPage));
    }
    private void Summary_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.MeasureVitalHomePage));
    }

    private void AdminImage_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.AdminHomePage));
    }
    #endregion

}
