using System;
using System.Diagnostics;
using System.Net.WebSockets;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using MiniKiosk_CFA.Helpers;
using Newtonsoft.Json.Linq;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.Advertisement;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Storage.Streams;

namespace MiniKiosk_CFA.Presentation.Pages.Guest;

public sealed partial class MeasureHeightWeight : Page
{
    private ClientWebSocket _webSocket;
    private static string tempLang = "";

    #region Contructor
    public MeasureHeightWeight()
    {
        this.InitializeComponent();
        ConnectWebSocket();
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

    #region Buttons
    private void HomeImage_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(Guest.GuestHomePage));
    }

    private void ArrowImage_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MainPage));
    }
    private void Summary_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.MeasureVitalHomePage));
    }
    #endregion


    private async void SaveData_Click(object sender, TappedRoutedEventArgs e)
    {
        SessionManager.Height = HeightTextBox.Text;   // <- from user input
        SessionManager.Weight = WeightTextBox.Text;
        SessionManager.BMI = BMITextBox.Text;

        await ShowMessage("Done", "Data saved successfully.");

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

    #region WebSocket to get and display on screen
    private async void ConnectWebSocket()
    {
        _webSocket = new ClientWebSocket();

        try
        {
            await _webSocket.ConnectAsync(new Uri("ws://192.168.1.101:1880/ws/data"), CancellationToken.None);
            await ReceiveMessages();
        }
        catch (Exception ex)
        {
            ExceptionModel exceptionEntry = new ExceptionModel();

            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Height Weight Measurement Page";

            await ExceptionLogger.LogExceptionAsync(exceptionEntry);
            var dialog = new ContentDialog
            {
                Title = "WebSocket Inaccessable",
                Content = ex.Message,
                CloseButtonText = "OK",
                XamlRoot = (this.Content as FrameworkElement)?.XamlRoot
            };
            await dialog.ShowAsync();
        }
    }

    private async Task ReceiveMessages()
    {
        var buffer = new byte[1024];

        while (_webSocket.State == WebSocketState.Open)
        {
            var result = await _webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
            if (result.MessageType == WebSocketMessageType.Text)
            {
                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                UpdateUIWithData(message);
            }
        }
    }

    private async void UpdateUIWithData(string json)
    {
        try
        {
            var data = JObject.Parse(json);

            DispatcherQueue.TryEnqueue(() =>
            {
                HeightTextBox.Text = data["height"]?.ToString() ?? "0";
                WeightTextBox.Text = data["weight"]?.ToString() ?? "0";
                BMITextBox.Text = data["bmi"]?.ToString() ?? "0";
            });
        }
        catch (Exception ex)
        {
            ExceptionModel exceptionEntry = new ExceptionModel();

            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Height Weight Measurement Page";

            await ExceptionLogger.LogExceptionAsync(exceptionEntry);
            var dialog = new ContentDialog
            {
                Title = "UI not Updating",
                Content = ex.Message,
                CloseButtonText = "OK",
                XamlRoot = (this.Content as FrameworkElement)?.XamlRoot
            };
            await dialog.ShowAsync();
        }
    }



    #endregion


    #region Function to Translate Hindi to English Vice-Versa
    private void UpdateTranslatedTexts()
    {
        patient_Kiosk.Text = Dictationary.Translate("patient_Kiosk");
        height.Text = Dictationary.Translate("height");
        weight.Text = Dictationary.Translate("weight");
        bmi.Text = Dictationary.Translate("bmi");
        please_take_off_shoes.Text = Dictationary.Translate("please_take_off_shoes");
        legs_straight_arms_side.Text = Dictationary.Translate("legs_straight_arms_side");
        look_straight_ahead.Text = Dictationary.Translate("look_straight_ahead");
        your_height_is.Text = Dictationary.Translate("your_height_is");
        your_weight_is.Text = Dictationary.Translate("your_weight_is");
        your_bmi_is.Text = Dictationary.Translate("your_bmi_is");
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

    private void TranslateText(object sender, RoutedEventArgs e)
    {
        // Create a helper class and pass `this` (MainPage instance)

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

    #endregion


}
