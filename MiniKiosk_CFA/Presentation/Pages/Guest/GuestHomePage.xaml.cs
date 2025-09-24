using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MiniKiosk_CFA.Helpers;
using Windows.Foundation;
using Windows.Foundation.Collections;   

namespace MiniKiosk_CFA.Presentation.Pages.Guest;

public sealed partial class GuestHomePage : Page
{
    private static string tempLang = "";

    #region Constructor
    public GuestHomePage()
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
    #endregion

    #region Loader Function
    private void ShowLoader(bool isVisible)
    {
        LoaderOverlay.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
    }
    #endregion

    #region Function to Clickable Measure Vitals Tab
    private  async void MeasureVitals(object sender, TappedRoutedEventArgs e)
    {

        ShowLoader(true);
        await Task.Delay(2000);
        ShowLoader(false);


        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.MeasureVitalHomePage));
    }
    private void MeasureVitalsBorder_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        MeasureVitalsBorder.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 0, 128)); // hover color
    }
    private void MeasureVitalsBorder_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        //MeasureVitalsBorder.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 120, 215)); // original #0078D7
        MeasureVitalsBorder.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 85, 99, 217));

    }
    #endregion

    #region  Function to Clickable Measure Height Weight
    private void MeasureHeightWeightBorder_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        MeasureHeightWeight.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 0, 128)); // hover color
    }

    private void MeasureHeightWeightBorder_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        //MeasureHeightWeight.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 120, 215)); // original #0078D7
        MeasureHeightWeight.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 165, 187));

    }
    private void HeightWeight_Clicked(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.MeasureHeightWeight));
    }
    #endregion

    #region Functions to clickable pulse rate Tab
    private void MeasurePulseRateBorder_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        PulseRateSPO.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 0, 128)); // hover color
    }

    private void MeasurePulseRateBorder_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        //PulseRateSPO.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 120, 215)); // original #0078D7
        PulseRateSPO.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 165, 187));
    }
    private void PulseRateSPO_Clicked(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.MeasureSPO_Pulse_rate));
    }
    #endregion

    #region Functions to clickable Blood Pressure Tab
    private void MeasureBPBorder_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        MeasureBP.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 0, 128)); // hover color
    }

    private void MeasureBPBorder_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        //MeasureBP.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 120, 215)); // original #0078D7
        MeasureBP.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 165, 187));
    }
    private void MeasureBP_Clicked(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.MeasureBP));
    }
    #endregion

    #region Function to Translate Hindi to English Vice-Versa
    private void UpdateTranslatedTexts()
    {
        hello.Text = Dictationary.Translate("hello");
        measure_vitals.Text = Dictationary.Translate("measure_vitals");
        plz_click_to_measure_vitals.Text = Dictationary.Translate("plz_click_to_measure_vitals");
        height.Text = Dictationary.Translate("height");
        please_select_below_toStart.Text = Dictationary.Translate("please_select_below_toStart");
        weight.Text = Dictationary.Translate("weight");
        bmi.Text = Dictationary.Translate("bmi");
        bp.Text = Dictationary.Translate("bp");
        pulse_rate.Text = Dictationary.Translate("pulse_rate");
        if (tempLang == "hi")
        {
            LanguageToggleButton.Content = "English";

        }
        else
        {
            LanguageToggleButton.Content = "हिन्दी";

        }

    }

    private void LanguageToggleButton_Click(object sender, RoutedEventArgs e)
    {
        if (LanguageToggleButton.Content.ToString() == "हिन्दी")
        {
            SessionManager.CurrentLanguage = "hi";

            Dictationary.SetLanguage("hi");
            UpdateTranslatedTexts();
            LanguageToggleButton.Content = "English";
        }
        else
        {
            SessionManager.CurrentLanguage = "en";

            Dictationary.SetLanguage("en");
            UpdateTranslatedTexts();
            LanguageToggleButton.Content = "हिन्दी";
        }
    }




    #endregion

}
