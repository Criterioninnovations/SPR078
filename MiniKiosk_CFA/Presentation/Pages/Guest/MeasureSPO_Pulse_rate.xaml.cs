using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using MiniKiosk_CFA.Helpers;
using System.IO.Ports;  // Replace RJCP.IO.Ports

using RJCPIO = RJCP.IO.Ports;
using SystemIO = System.IO.Ports;


namespace MiniKiosk_CFA.Presentation.Pages.Guest;

public sealed partial class MeasureSPO_Pulse_rate : Page
{

    #region Global Declaration
    //private SerialPort _serialPort;
    private readonly DispatcherQueue _dispatcherQueue;
    private static string tempLang = "";

    private SystemIO.SerialPort? _serialPort;         // For Windows
    private RJCPIO.SerialPortStream? _serialPortLinux; // For Linux / 


    private SerialPort _serialPortARM;
    private CancellationTokenSource _cancellationTokenSource;

    #endregion

    #region Constructor
    public MeasureSPO_Pulse_rate()
    {
        this.InitializeComponent();

        try
        {
            _dispatcherQueue = DispatcherQueue.GetForCurrentThread();

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.Close();
                    _serialPort.Dispose();
                    _serialPort = null;
                }
            }
            else {
                if (_serialPortLinux != null && _serialPortLinux.IsOpen)
                {
                    _serialPortLinux.Close();
                    _serialPortLinux.Dispose();
                    _serialPortLinux = null;
                }
            }
                _ = InitializeAsync();
        }
        catch (Exception ex)
        {
             ShowMessage("Constructor", ex.Message);

        }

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
    }

    #endregion
    private async Task InitializeAsync()
    {
        try
        {
            PortModel data = await LoadPortModelAsync();

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                string portName = data?.SPO2_PulseRate; // fallback to COM3 if null
                OpenPort(portName);
            }
            else
            {
                _ = Task.Run(() => OpenLinuxPort(data?.SPO2_PulseRate));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error initializing serial port: " + ex.Message);
            await ShowMessage("Port Init Error", ex.Message);
        }
    }


    #region Function to Get USB File Data
    private async Task<PortModel> LoadPortModelAsync()
    {
        try
        {
            string filePath = GetLogFilePath(); // Replace with your actual file path method
            string json = await File.ReadAllTextAsync(filePath);
            PortModel model = JsonSerializer.Deserialize<PortModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return model ; // Return model or empty if deserialization fails
        }
        catch (Exception ex)
        {
            await ShowMessage("Failed to Load  File USB", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Measure SPO2 Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
            return new PortModel();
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
                return Path.Combine(helpersFolder, "USBPort.json");
            }
            else
            {
                var jsonFile = Path.Combine(AppContext.BaseDirectory, "Helpers", "USBPort.json");
                return jsonFile;
            }
        }
        catch(Exception ex)
        {
              ShowMessage("Failed to Load  File USB", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Measure SPO2 Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
            return null;
        }
    }

    #endregion

    #region Linux Code to OPen port and update UI

    //private async void OpenLinuxPort(string portName)
    //{
    //    try
    //    {
    //        var serialPort = new SerialPort
    //        {
    //            PortName = portName,
    //            BaudRate = 115200,
    //            Parity = Parity.None,
    //            DataBits = 8,
    //            StopBits = StopBits.One,
    //            Encoding = System.Text.Encoding.ASCII,
    //            NewLine = "\r\n"
    //        };

    //        serialPort.Open();

    //        _dispatcherQueue.TryEnqueue(async () =>
    //        {
    //            var dialog = new ContentDialog
    //            {
    //                Title = "Serial Port",
    //                Content = "Listening to serial port via System.IO.Ports...",
    //                CloseButtonText = "OK",
    //                XamlRoot = this.XamlRoot
    //            };
    //            await dialog.ShowAsync();
    //        });

    //        while (true)
    //        {
    //            string line = serialPort.ReadLine()?.Trim();

    //            if (string.IsNullOrWhiteSpace(line)) continue;
    //            if (!line.StartsWith("SPO2")) continue;

    //            string[] parts = line.Split(',');

    //            if (parts.Length != 3) continue;

    //            if (int.TryParse(parts[1], out int spo2) && int.TryParse(parts[2], out int pulse))
    //            {
    //                if (spo2 > 0 && pulse > 0)
    //                {
    //                    _dispatcherQueue.TryEnqueue(() =>
    //                    {
    //                        SpO2TextBox.Text = spo2.ToString();
    //                        PulseTextBox.Text = pulse.ToString();
    //                    });
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        await ExceptionLogger.LogExceptionAsync(new ExceptionModel
    //        {
    //            Timestamp = DateTime.Now.ToString(),
    //            Message = ex.Message,
    //            Module = "SPO2 and Pulse rate Page"
    //        });

    //        _dispatcherQueue.TryEnqueue(() =>
    //        {
    //            var dialog = new ContentDialog
    //            {
    //                Title = "Open Port Error",
    //                Content = ex.Message,
    //                CloseButtonText = "OK",
    //                XamlRoot = (this.Content as FrameworkElement)?.XamlRoot
    //            };

    //            _ = dialog.ShowAsync(); // fire-and-forget
    //        });
    //    }
    //}


    private async void OpenLinuxPort(string portName)
    {
        try
        {
            _serialPortARM = new SerialPort
            {
                PortName = portName,
                BaudRate = 115200,
                Parity = Parity.None,
                DataBits = 8,
                StopBits = StopBits.One,
                Encoding = System.Text.Encoding.ASCII,
                NewLine = "\r\n"
            };

            _serialPortARM.Open();
            _cancellationTokenSource = new CancellationTokenSource();
            CancellationToken token = _cancellationTokenSource.Token;

            _dispatcherQueue.TryEnqueue(async () =>
            {
                var dialog = new ContentDialog
                {
                    Title = "Serial Port",
                    Content = "Listening to serial port via System.IO.Ports...",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };
                await dialog.ShowAsync();
            });

            await Task.Run(() =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        string line = _serialPortARM.ReadLine()?.Trim();

                        if (string.IsNullOrWhiteSpace(line)) continue;
                        if (!line.StartsWith("SPO2")) continue;

                        string[] parts = line.Split(',');

                        if (parts.Length != 3) continue;

                        if (int.TryParse(parts[1], out int spo2) && int.TryParse(parts[2], out int pulse))
                        {
                            if (spo2 > 0 && pulse > 0)
                            {
                                _dispatcherQueue.TryEnqueue(() =>
                                {
                                    SpO2TextBox.Text = spo2.ToString();
                                    PulseTextBox.Text = pulse.ToString();
                                });
                            }
                        }
                    }
                    catch (TimeoutException)
                    {
                        // Ignore timeout exceptions
                    }
                }
            });
        }
        catch (Exception ex)
        {
            await ExceptionLogger.LogExceptionAsync(new ExceptionModel
            {
                Timestamp = DateTime.Now.ToString(),
                Message = ex.Message,
                Module = "SPO2 and Pulse rate Page"
            });

            _dispatcherQueue.TryEnqueue(() =>
            {
                var dialog = new ContentDialog
                {
                    Title = "Open Port Error",
                    Content = ex.Message,
                    CloseButtonText = "OK",
                    XamlRoot = (this.Content as FrameworkElement)?.XamlRoot
                };

                _ = dialog.ShowAsync(); // fire-and-forget
            });
        }
    }




    #endregion


    #region Windows Code To open Port read data and update UI
    public async void OpenPort(string portName)
    {
        try
        {
            _serialPort = new SystemIO.SerialPort(portName, 115200, SystemIO.Parity.None, 8, SystemIO.StopBits.One)
            {
                Encoding = System.Text.Encoding.ASCII
            };

            _serialPort.DataReceived += SerialPort_DataReceived;
            _serialPort.Open();
        }
        catch (Exception ex) {
            ExceptionModel exceptionEntry = new ExceptionModel();

            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "SPO2 and Pulse rate Page";

            await ExceptionLogger.LogExceptionAsync(exceptionEntry);
            var dialog = new ContentDialog
            {
                Title = "Port not selected, Please select port.",
                Content = ex.Message,
                CloseButtonText = "OK",
                XamlRoot = (this.Content as FrameworkElement)?.XamlRoot
            };
            await dialog.ShowAsync();
        }
    }

    private async void SerialPort_DataReceived(object sender, SystemIO.SerialDataReceivedEventArgs e)
    {
        try
        {
            string rawData = _serialPort.ReadExisting().Trim();
            Console.WriteLine("Data received: " + rawData);

            string[] lines = rawData.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                if (!line.StartsWith("SPO2")) continue;

                string[] parts = line.Split(',');

                if (parts.Length != 3)
                {
                    Console.WriteLine("Unexpected data format: " + line);
                    continue;
                }

                string spo2Value = parts[1];
                string pulseValue = parts[2];

                if (int.TryParse(spo2Value, out int spo2) && int.TryParse(pulseValue, out int pulse))
                {
                    if (spo2 > 0 && pulse > 0)
                    {
                        await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(
                     Windows.UI.Core.CoreDispatcherPriority.Normal, () =>
                     {
                         SpO2TextBox.Text = spo2.ToString();
                         PulseTextBox.Text = pulse.ToString();
                     });

                    }
                    else
                    {
                        Console.WriteLine("Zero or invalid SPO2/Pulse values. Skipped.");
                    }
                }
                else
                {
                    Console.WriteLine("Failed to parse integers from data: " + line);
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionModel exceptionEntry = new ExceptionModel();

            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "SPO2 and Pulse rate Page";

            await ExceptionLogger.LogExceptionAsync(exceptionEntry);
            var dialog = new ContentDialog
            {
                Title = "Serial Data receiving Error",
                Content = ex.Message,
                CloseButtonText = "OK",
                XamlRoot = (this.Content as FrameworkElement)?.XamlRoot
            };
            await dialog.ShowAsync();
        }
    }
    #endregion

    #region Buttons
    private void HomeImage_Click(object sender, TappedRoutedEventArgs e)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;
            }

            if (_serialPortLinux != null && _serialPortLinux.IsOpen)
            {
                _serialPortLinux.Close();
                _serialPortLinux.Dispose();
                _serialPortLinux = null;
            }
        }
        else
        {
            _cancellationTokenSource?.Cancel();

            if (_serialPortARM != null && _serialPortARM.IsOpen)
            {
                _serialPortARM.Close();
                _serialPortARM.Dispose();
                _serialPortARM = null;
            }
        }


        this.Frame.Navigate(typeof(Guest.GuestHomePage));
    }

    private void ArrowImage_Click(object sender, TappedRoutedEventArgs e)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;
            }

            if (_serialPortLinux != null && _serialPortLinux.IsOpen)
            {
                _serialPortLinux.Close();
                _serialPortLinux.Dispose();
                _serialPortLinux = null;
            }
        }
        else
        {
            _cancellationTokenSource?.Cancel();

            if (_serialPortARM != null && _serialPortARM.IsOpen)
            {
                _serialPortARM.Close();
                _serialPortARM.Dispose();
                _serialPortARM = null;
            }
        }
        this.Frame.Navigate(typeof(MainPage));
    }
    private void Summary_Click(object sender, TappedRoutedEventArgs e)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;
            }

            if (_serialPortLinux != null && _serialPortLinux.IsOpen)
            {
                _serialPortLinux.Close();
                _serialPortLinux.Dispose();
                _serialPortLinux = null;
            }
        }
        else
        {
            _cancellationTokenSource?.Cancel();

            if (_serialPortARM != null && _serialPortARM.IsOpen)
            {
                _serialPortARM.Close();
                _serialPortARM.Dispose();
                _serialPortARM = null;
            }
        }
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.MeasureVitalHomePage));
    }
    private async void SaveData_Click(object sender, TappedRoutedEventArgs e)
    {
        SessionManager.SPO2 = SpO2TextBox.Text;   // <- from user input
        SessionManager.Pulse_Rate = PulseTextBox.Text;

        await ShowMessage("Done", "Data saved successfully.");


    }

    #endregion

    #region Function to Translate Hindi to English Vice-Versa
    private async void UpdateTranslatedTexts()
    {
        try
        {
            patient_Kiosk.Text = Dictationary.Translate("patient_Kiosk");
            pulse_rate.Text = Dictationary.Translate("pulse_rate");
            please_sure_temp_of_hand.Text = Dictationary.Translate("please_sure_temp_of_hand");
            before_apply_keep_body_relax.Text = Dictationary.Translate("before_apply_keep_body_relax");
            insert_your_index_finger.Text = Dictationary.Translate("insert_your_index_finger");
            hold_finger_still.Text = Dictationary.Translate("hold_finger_still");
            keep_hand_steady.Text = Dictationary.Translate("keep_hand_steady");
            your_spo2_is.Text = Dictationary.Translate("your_spo2_is");
            your_pulse_rate_is.Text = Dictationary.Translate("your_pulse_rate_is");

            //GuestLogin.Content = Dictationary.Translate("GuestLogin");
            if (tempLang == "hi")
            {
                LanguageToggleButton.Content = "English";
            }
            else
            {
                LanguageToggleButton.Content = "हिन्दी";
            }
        }
        catch (Exception ex)
        {
            await ShowMessage("Failed to update text", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Measure SPO2 Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
        }
    }

    private async void TranslateText(object sender, RoutedEventArgs e)
    {
        try
        {
            if (LanguageToggleButton.Content.ToString() == "हिन्दी")
            {
                SessionManager.CurrentLanguage = "hi";
                Dictationary.SetLanguage("hi");
                UpdateTranslatedTexts(); // use helper
                LanguageToggleButton.Content = "English";
            }
            else
            {
                SessionManager.CurrentLanguage = "en";
                Dictationary.SetLanguage("en");
                UpdateTranslatedTexts(); // use helper
                LanguageToggleButton.Content = "हिन्दी";
            }
        }
        catch(Exception ex)
        {
            await ShowMessage("Failed to update text", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Measure SPO2 Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
        }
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

   


}
