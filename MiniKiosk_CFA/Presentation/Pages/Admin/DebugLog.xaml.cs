using System;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.Networking;
using SystemIO = System.IO.Ports;


namespace MiniKiosk_CFA.Presentation.Pages.Admin;

public sealed partial class DebugLog : Page
{
    private SystemIO.SerialPort? _serialPort;
    private readonly StringBuilder _buffer = new();
    private readonly StringBuilder _display = new();
    private readonly DispatcherTimer _timer;
    private static int _portCount = 0;

    public DebugLog()
    {
        this.InitializeComponent();
        //_timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        //_timer.Tick += (s, e) => FlushBufferToUI();
        //_timer.Start();
        //LoadAvailablePorts();
    }

    #region Button Navigation & Disposal

    private void ArrowImage_Click(object sender, TappedRoutedEventArgs e)
    {
        DisposeSerialPort();
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.MainPage));
    }

    private void AdminImage_Click(object sender, TappedRoutedEventArgs e)
    {
        DisposeSerialPort();
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.AdminHomePage));
    }

    private void DisposeSerialPort()
    {
        try
        {
            if (_serialPort != null)
            {
                if (_serialPort.IsOpen)
                {
                    //_serialPort.DataReceived -= SerialPort_DataReceived;
                    _serialPort.Close();
                }
                _serialPort.Dispose();
                _serialPort = null;
            }
        }
        catch (Exception ex)
        {
            _ = ShowMessage("Error while closing port", ex.Message);
        }
    }

    #endregion

    #region Serial Port

    private async void LoadAvailablePorts()
    {
        try
        {
            string[] ports;

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                ports = SerialPort.GetPortNames();
            }
            else
            {
                var usbPorts = Directory.GetFiles("/dev", "ttyUSB*");
                var acmPorts = Directory.GetFiles("/dev", "ttyACM*");
                ports = usbPorts.Concat(acmPorts).OrderBy(p => p).ToArray();
            }

            PortSelector.ItemsSource = ports;
        }
        catch (Exception ex)
        {
            await ShowMessage("LoadAvailablePorts Function", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Admin Module Debug Log Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
        }
    }


    private async void PortSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        DisposeSerialPort();

        string? selectedPort = PortSelector.SelectedItem as string;
        if (string.IsNullOrWhiteSpace(selectedPort)) return;
        await ShowMessage("Current Port", selectedPort);

        try
        {
            _serialPort = new SystemIO.SerialPort
            {
                PortName = selectedPort,
                BaudRate = 115200,
                Parity = Parity.None,
                DataBits = 8,
                StopBits = StopBits.One,
                Encoding = System.Text.Encoding.ASCII,
                NewLine = "\r\n",  // use \r\n for most embedded Linux serial output
                DtrEnable = true,
                RtsEnable = true
            };

            _serialPort.Open();
            await Task.Delay(500);

            if (_serialPort != null && _serialPort.IsOpen)
            {
                await ShowMessage("Success", "Port Opened");
            }
            else
            {
                await ShowMessage("Error", "Port not opened");
                return;
            }

            // Start background task to read serial data continuously
            _ = Task.Run(async () =>
            {
                try
                {
                    while (_serialPort != null && _serialPort.IsOpen)
                    {
                        string line = _serialPort.ReadLine()?.Trim() ?? "";

                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        _display.AppendLine(line);

                        // Keep last 300 lines
                        var lines = _display.ToString().Split(Environment.NewLine);
                        if (lines.Length > 300)
                        {
                            _display.Clear();
                            _display.Append(string.Join(Environment.NewLine, lines[^300..]));
                        }
                        DispatcherQueue.TryEnqueue(() =>
                        {
                            DataOutput.Text = _display.ToString();
                            DataScrollViewer.ChangeView(null, DataScrollViewer.ScrollableHeight, null);
                        });

                    }
                }
                catch (Exception ex)
                {
                     DispatcherQueue.TryEnqueue(() =>
                    {
                        DataOutput.Text += $"[Read Error] {ex.Message}\n";
                    });
                }
            });
        }
        catch (Exception ex)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                DataOutput.Text += $"[Error Opening Port] {ex.Message}\n";
            });
            await ShowMessage("PortSelector_SelectionChanged Function", ex.Message);

            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Admin Module Debug Log Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
        }
    }




    //private async void PortSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //{
    //    DisposeSerialPort();

    //    string? selectedPort = PortSelector.SelectedItem as string;
    //    if (string.IsNullOrWhiteSpace(selectedPort)) return;
    //    await ShowMessage("Current Port", selectedPort);

    //    try
    //    {
    //        _serialPort = new SystemIO.SerialPort
    //        {
    //            PortName = selectedPort,
    //            BaudRate = 115200,
    //            Parity =   Parity.None,
    //            DataBits = 8,
    //            StopBits = StopBits.One,
    //            Encoding = System.Text.Encoding.ASCII,
    //            NewLine = "\n",       // try "\n" first
    //            DtrEnable = true,   // ✅ Important for many USB serial devices
    //            RtsEnable = true    // ✅ Optional but helpful
    //        };

    //        _serialPort.DataReceived += SerialPort_DataReceived;
    //        _serialPort.Open();
    //        await Task.Delay(500);

    //        if (_serialPort != null && _serialPort.IsOpen)
    //        {
    //           await ShowMessage("Success", "port Opened");
    //        }
    //        else
    //        {
    //            await ShowMessage("Success", "port not Opened");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        DispatcherQueue.TryEnqueue(() =>
    //        {
    //            DataOutput.Text += $"[Error Opening Port] {ex.Message}\n";
    //        });
    //        await ShowMessage("PortSelector_SelectionChanged Function", ex.Message);
    //    }
    //}


    //private  void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    //{
    //    try
    //    {

    //        if (_serialPort == null || !_serialPort.IsOpen) return;
    //        //string data = _serialPort.ReadExisting();
    //        string data = _serialPort.ReadExisting();
    //        //lock (_buffer)
    //        //{
    //        //    _buffer.Append(data);
    //        //}
    //        DispatcherQueue.TryEnqueue(() =>
    //        {
    //            _display.Append(data);

    //            var lines = _display.ToString().Split(Environment.NewLine);
    //            if (lines.Length > 300)
    //            {
    //                _display.Clear();
    //                _display.Append(string.Join(Environment.NewLine, lines[^300..]));
    //            }

    //            DataOutput.Text = _display.ToString();
    //            DataScrollViewer.ChangeView(null, DataScrollViewer.ScrollableHeight, null);
    //        });

    //    }
    //    catch (Exception ex)
    //    {
    //        lock (_buffer)
    //        {
    //            _buffer.AppendLine($"[Error] {ex.Message}");
    //        }
    //    }
    //}


    //#region UI Display & Buffer Flush

    //private async void FlushBufferToUI()
    //{
    //    try
    //    {
    //        string chunk;
    //        lock (_buffer)
    //        {
    //            if (_buffer.Length == 0) return;
    //            chunk = _buffer.ToString();
    //            _buffer.Clear();
    //        }

    //        _display.Append(chunk);

    //        var lines = _display.ToString().Split(Environment.NewLine);
    //        if (lines.Length > 300)
    //        {
    //            _display.Clear();
    //            _display.Append(string.Join(Environment.NewLine, lines[^300..]));
    //        }

    //        DataOutput.Text = _display.ToString();
    //        DataScrollViewer.ChangeView(null, DataScrollViewer.ScrollableHeight, null);
    //    }
    //    catch (Exception ex)
    //    {
    //        await ShowMessage("FlushBufferToUI Function", ex.Message);
    //    }
    //}
    //private void LogToFile(string message)
    //{
    //    var logPath = Path.Combine(ApplicationData.Current.LocalFolder.Path, "serial_log.txt");
    //    File.AppendAllText(logPath, $"{DateTime.Now:HH:mm:ss} - {message}\n");
    //}

    //#endregion






    #endregion


    #region Utility

    private async Task ShowMessage(string title, string message)
    {
        var dialog = new ContentDialog
        {
            Title = title,
            Content = message,
            CloseButtonText = "OK",
            XamlRoot = this.XamlRoot
        };

        await dialog.ShowAsync();
    }

    private void ShowLoader(bool isVisible)
    {
        LoaderOverlay.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void RefreshPorts_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            ShowLoader(true);
            await Task.Delay(2000);
            ShowLoader(false);

            LoadAvailablePorts();

            _display.Clear();
            _buffer.Clear();
            DataOutput.Text = string.Empty;
        }
        catch (Exception ex)
        {
            await ShowMessage("RefreshPorts_Click Function", ex.Message);
        }
    }

    #endregion
}
