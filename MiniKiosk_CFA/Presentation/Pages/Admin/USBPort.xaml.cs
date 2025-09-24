


using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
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
using RJCP.IO.Ports;
using Windows.Foundation;
using RJCPIO = RJCP.IO.Ports;
using Windows.Foundation.Collections;

namespace MiniKiosk_CFA.Presentation.Pages.Admin;

public sealed partial class USBPort : Page
{
    private RJCPIO.SerialPortStream? _serialPortLinux; // For Linux / Pi

    #region Constructor

    public USBPort()
    {
        this.InitializeComponent();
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


    #region Function to get available port
    private string[] GetAvailablePorts()
    {
        try
        {
            var ports = GetLowPort();
            foreach (var port in ports)
            {
                Console.WriteLine("Detected port: " + port);
            }
            return ports; // ✅ Return the array here
        }
        catch (Exception ex)
        {
             ShowMessage("Failed to Get Ports", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Admin Module USB Port";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);

            return null;
        }
    }

    private string[] GetLowPort()
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                string[] ports = SerialPort.GetPortNames();
                foreach (string port in ports)
                {
                    Console.WriteLine(port);
                }
                return ports;
            }
            else
            {
                var usbPorts = Directory.GetFiles("/dev", "ttyUSB*");
                var acmPorts = Directory.GetFiles("/dev", "ttyACM*");
                return usbPorts.Concat(acmPorts)
                               .OrderBy(p => p)
                               .ToArray();
            }
        }
        catch (Exception ex)
        {
            ShowMessage("Failed to Get Ports", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Admin Module USB Port";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);

            return null;
        }
    }



    private void RefreshAllPorts()
    {
        var ports = GetAvailablePorts();
        SPO2PortComboBox.ItemsSource = ports;
        HeightPortComboBox.ItemsSource = ports;
        BPPortComboBox.ItemsSource = ports;
    }
    #endregion


    #region Refresh Button
    private async void RefreshSPO2Ports_Click(object sender, RoutedEventArgs e)
    {
        ShowLoader(true);
        await Task.Delay(2000);
        ShowLoader(false);
        SPO2PortComboBox.ItemsSource = GetAvailablePorts();
    }

    private async void RefreshHeightPorts_Click(object sender, RoutedEventArgs e)
    {
        ShowLoader(true);
        await Task.Delay(2000);
        ShowLoader(false);
        HeightPortComboBox.ItemsSource = GetAvailablePorts();
    }

    private async void RefreshBPPorts_Click(object sender, RoutedEventArgs e)
    {
        ShowLoader(true);
        await Task.Delay(2000);
        ShowLoader(false);
        BPPortComboBox.ItemsSource = GetLowPort();
    }
    private async void RefreshPrinterPorts_Click(object sender, RoutedEventArgs e)
    {
        ShowLoader(true);
        await Task.Delay(2000);
        ShowLoader(false);
        PrinterPortComboBox.ItemsSource = GetLowPort();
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
    #region Loader Function
    private void ShowLoader(bool isVisible)
    {
        LoaderOverlay.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
    }
    #endregion


    #region Update Button Click Handler to Update Ports
    private async void UpdatePort_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            PortModel portModel = new PortModel
            {
                Height_Weight = HeightPortComboBox.SelectedItem?.ToString() ?? "",
                SPO2_PulseRate = SPO2PortComboBox.SelectedItem?.ToString() ?? "",
                BP = BPPortComboBox.SelectedItem?.ToString() ?? "",
                Printer = PrinterPortComboBox.SelectedItem?.ToString() ?? ""
            };

            string filePath = GetLogFilePath(); // Implement this method to get JSON file path
            string json = JsonSerializer.Serialize(portModel, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(filePath, json);
            ShowLoader(true);
            await Task.Delay(2000);
            ShowLoader(false);
            await ShowMessage("Success", "Port Updated Successfully");
        }
        catch (Exception ex)
        {
            await ShowMessage("Failed to Update Ports", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Admin Module USB Port";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
        }
    }

    #endregion

    #region Get JSON File
    private string GetLogFilePath()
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
    #endregion
}
