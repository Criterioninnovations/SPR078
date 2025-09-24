using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using MiniKiosk_CFA.Helpers;
using RJCP.IO.Ports;
using System;
using System.IO.Ports;  // Keep if you want to use System.IO.Ports.SerialPort explicitly
using System.Threading.Tasks;

namespace MiniKiosk_CFA.Presentation.Pages.Guest;

public sealed partial class MeasureBP : Page
{
    private static string tempLang = "";


    public MeasureBP()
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
    }


    #region Button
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



    #region Function to Translate Hindi to English Vice-Versa
    private async void UpdateTranslatedTexts()
    {
        try
        {
            patient_Kiosk.Text = Dictationary.Translate("patient_Kiosk");
            make_sure_arm_support.Text = Dictationary.Translate("make_sure_arm_support");
            tighten_the_cuff.Text = Dictationary.Translate("tighten_the_cuff");
            press_the_start_button_on_bp.Text = Dictationary.Translate("press_the_start_button_on_bp");
            your_bp_is.Text = Dictationary.Translate("your_bp_is");
            place_cuff_one_inch_above.Text = Dictationary.Translate("place_cuff_one_inch_above");
            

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
