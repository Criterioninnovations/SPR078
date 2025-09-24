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
using MiniKiosk_CFA.Helpers;
using RJCP.IO.Ports;
using Windows.Foundation;
using Windows.Foundation.Collections;



namespace MiniKiosk_CFA.Presentation.Pages;

public sealed partial class MeasureVitalHomePage : Page
{
    private static string tempLang = "";
    private static readonly string LogFilePath = GetLogFilePath();

    PortModel portModel = new PortModel();
    private static int i = 0;
    #region Constructor
    public MeasureVitalHomePage()
    {
        this.InitializeComponent();
        var lang = SessionManager.CurrentLanguage;
        if (lang == "hi")
        {
            tempLang = "hi";
            Dictationary.SetLanguage("hi");
            UpdateTranslatedTexts();
        }
        else
        {
            tempLang = "en";
            Dictationary.SetLanguage("en");
            UpdateTranslatedTexts();
        }

        #region Values Setting from Session
        if (SessionManager.Height != "0")
        {
            MeasuredHeightData.Text = SessionManager.Height;
        }
        if (SessionManager.Weight != "0")
        {
            MeasuredWeightData.Text = SessionManager.Weight;
        }
        if (SessionManager.BMI != "0")
        {
            MeasuredbmiData.Text = SessionManager.BMI;
        }
        if (SessionManager.SPO2 != "0")
        {
            MeasuredSPO2Data.Text = SessionManager.SPO2;
        }
        if (SessionManager.Pulse_Rate != "0")
        {
            Measuredpulse_rateData.Text = SessionManager.Pulse_Rate;
        }





        #endregion



    }

    #endregion

    #region Button
    private void HomeImage_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.GuestHomePage));
    }
    private void ArrowImage_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.MainPage));
    }


    private void MeasureHightBox(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.MeasureHeightWeight));
    }
    private void MeasurePulseRateBox(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.MeasureSPO_Pulse_rate));
    }
    private void MeasureBPBox(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.MeasureBP));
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

    #region Translation
    private void TrasnlateTextbutton(object sender, RoutedEventArgs e)
    {
        try
        {
            if (LanguageButton.Content.ToString() == "हिन्दी")
            {
                SessionManager.CurrentLanguage = "hi";
                Dictationary.SetLanguage("hi");
                UpdateTranslatedTexts();
                LanguageButton.Content = "English";
            }
            else
            {
                SessionManager.CurrentLanguage = "en";
                Dictationary.SetLanguage("en");
                UpdateTranslatedTexts();
                LanguageButton.Content = "हिन्दी";
            }
        }
        catch (Exception ex)
        {
            ShowMessage("Failed to update text", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Summary Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
        }
    }
    private void UpdateTranslatedTexts()
    {
        try
        {
            patient_Kiosk.Text = Dictationary.Translate("patient_Kiosk");
            please_select_below_toStart.Text = Dictationary.Translate("please_select_below_toStart");
            height2.Text = Dictationary.Translate("height2");
            weight2.Text = Dictationary.Translate("weight2");

            bmi2.Text = Dictationary.Translate("bmi2");
            pulse_rate2.Text = Dictationary.Translate("pulse_rate2");
            bp2.Text = Dictationary.Translate("bp2");
            spo2.Text = Dictationary.Translate("spo2");
            bodyfat.Text = Dictationary.Translate("bodyfat");
            bmr.Text = Dictationary.Translate("bmr");
            body_water.Text = Dictationary.Translate("body_water");
            if (tempLang == "hi")
            {
                LanguageButton.Content = "English";
            }

            else
            {
                LanguageButton.Content = "हिन्दी";
            }
        }
        catch (Exception ex)
        {
            ShowMessage("Failed to update text", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Summary Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);

        }
    }
    #endregion

    #region Loader Function
    private void ShowLoader(bool isVisible)
    {
        LoaderOverlay.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
    }
    #endregion

    #region Print Button Click
    public async void Print_Clicks(object sender, RoutedEventArgs e)
    {
        try
        {
            ShowLoader(true);
            await Task.Delay(2000);
            ShowLoader(false);
            LoadExceptionsAsyncUSB();
            if (portModel.Printer == "")
            {
                return;
            }

        PatientModel patientModel = new PatientModel();
        patientModel.Height = 0;
        patientModel.Weight = 0;
        patientModel.BMI = 0;
        patientModel.SPO2 = Convert.ToInt32(SessionManager.SPO2);
        patientModel.pulserate = Convert.ToInt32(SessionManager.Pulse_Rate);

        patientModel.BP = "0";
        patientModel.CurrentDateTime = DateTime.Now;
        await LogExceptionAsync(patientModel);

        string devicePath = "";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
                devicePath = portModel.Printer!;
        }
        else
        {
             devicePath = portModel.Printer!;
         }
        string date = DateTime.Now.ToString();
        
        
        
        string printText = $@"
******************************
           PATIENT KIOSK      
******************************
           Vital Summary

DATE: {date}
NAME: Guest
Age/Gender: 0 years/ NA
MACHINE NAME: CT Patient kiosk

Measured Parameters
--------------------
Height          : 0 cm
Weight          : 0 kg
BMI             : 0 kg/m2
Blood Pressure  : Not Measured/ mmHg
SpO2            : {MeasuredSPO2Data.Text} %
Pulse Rate      : {Measuredpulse_rateData.Text} bpm

Estimated Parameters (Approx)
-----------------------------
Body Fat            : NA
Basal Metabolic Rate: NA
Total Body Water    : NA

******************************
Powered By: Criterion Technologies.
******************************
";

        // Convert string to bytes and add ESC/POS cut command
        var textBytes = System.Text.Encoding.ASCII.GetBytes(printText);
        var cutCommand = new byte[] { 0x1D, 0x56, 0x00 }; // ESC/POS full cut

       
            using var stream = new FileStream(devicePath, FileMode.Open, FileAccess.Write);
            stream.Write(textBytes, 0, textBytes.Length);
            stream.Write(cutCommand, 0, cutCommand.Length);
            stream.Flush();


            

        }
        catch (Exception ex)
        {
            ExceptionModel exceptionEntry = new ExceptionModel();

            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Summary Page";

            await ExceptionLogger.LogExceptionAsync(exceptionEntry);
            var dialog = new ContentDialog
            {
                Title = "Serial Port",
                Content = ex.Message,
                CloseButtonText = "OK",
                XamlRoot = (this.Content as FrameworkElement)?.XamlRoot
            };
            await dialog.ShowAsync();
        }


    }


    #endregion


    #region  Save Test History Data in File 
    public static async Task LogExceptionAsync(PatientModel exceptionEntry)
    {
        try
        {
            List<PatientModel> logs = new List<PatientModel>();

            if (File.Exists(LogFilePath))
            {
                var existingJson = await File.ReadAllTextAsync(LogFilePath);
                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    try
                    {
                        logs = JsonSerializer.Deserialize<List<PatientModel>>(existingJson) ?? new List<PatientModel>();
                    }
                    catch (JsonException)
                    {
                        // If corrupted or not an array, start fresh
                        logs = new List<PatientModel>();
                    }
                }
            }
            logs.Add(exceptionEntry); // append new log

            var newJson = JsonSerializer.Serialize(logs, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(LogFilePath, newJson);
        }
        catch (Exception ex)
        {
            ExceptionModel exceptionEntrys = new ExceptionModel();
            exceptionEntrys.Timestamp = DateTime.Now.ToString();
            exceptionEntrys.Message = ex.Message;
            exceptionEntrys.Module = "Summary Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntrys);
        }
    }

    private static string GetLogFilePath()
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var exePath = AppContext.BaseDirectory;
                var projectRoot = Path.GetFullPath(Path.Combine(exePath, "..", "..", ".."));
                var helpersFolder = Path.Combine(projectRoot, "Helpers");
                return Path.Combine(helpersFolder, "TestHistory.json");
            }
            else
            {
                var jsonFile = Path.Combine(AppContext.BaseDirectory, "Helpers", "TestHistory.json");
                return jsonFile;
            }
        }
        catch(Exception ex) {
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Summary Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
            return null;
        }
    }
    #endregion


    #region Function to load Data from File
    private async void LoadExceptionsAsyncUSB()
    {
        try
        {
            string logPath = GetLogFilePathUSB();

            if (File.Exists(logPath))
            {
                var json = await File.ReadAllTextAsync(logPath);

                var portModels = JsonSerializer.Deserialize<PortModel>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                portModel.Printer = portModels.Printer;

                if (portModels.Printer == "")
                {
                    await ShowMessage("Failed", "Please select the port..! Contact Admin.");
                    ExceptionModel exceptionEntry = new ExceptionModel();
                    exceptionEntry.Timestamp = DateTime.Now.ToString();
                    exceptionEntry.Message = "Printer port not selected";
                    exceptionEntry.Module = "Summary Page";
                    ExceptionLogger.LogExceptionAsync(exceptionEntry);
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
            exceptionEntry.Module = "Summary Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);


        }
    }

    private string GetLogFilePathUSB()
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var exePath = AppContext.BaseDirectory;
                var projectRoot = Path.GetFullPath(Path.Combine(exePath, "..", "..", ".."));
                var helpersFolder = Path.Combine(projectRoot, "Helpers");
                return Path.Combine(helpersFolder, "USBPort.json");
            }
            else
            {
                var jsonFile = Path.Combine(AppContext.BaseDirectory, "Helpers", "USBPort.json");
                return jsonFile;
            }
        }
        catch (Exception ex)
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

}
