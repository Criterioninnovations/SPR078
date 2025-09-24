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
using Windows.Foundation;
using Windows.Foundation.Collections;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace MiniKiosk_CFA.Presentation.Pages.Admin;
/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class AdminHomePage : Page
{
    public AdminHomePage()
    {
        this.InitializeComponent();
    }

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
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.MeasureVitalHomePage   ));
    }
    private void ErrorLogTab_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.ExceptionLog));

        //this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.ErrorLog));
    }
    private void ChangePassword_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.AdminChangePassword));

        //this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.ChangePassword));
    }
    private void DebugTab_Clicked(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.DebugLog));
    }
    private void MachineInOutTab_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.MachineInOut));
    }
    private void TestHistoryTab_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.TestHistory));

        //this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.TestHistory));
    }
    private void USBSelectTab_Click(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.USBPort));
    }
    #endregion

    #region Functions to clickable USB Port Tab
    private void USBportBorder_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        USBPort.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 0, 128)); // hover color
    }

    private void USBPortBorder_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        //USBPort.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 120, 215)); // original #0078D7
        USBPort.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 165, 187));
       

    }
    private void PulseRateSPO_Clicked(object sender, TappedRoutedEventArgs e)
    {
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.MeasureSPO_Pulse_rate));
    }
    #endregion

    #region Functions to clickable Debugging Tab
    private void DebugTab_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        DebugTab.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 0, 128)); // hover color
    }

    private void DebugTab_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        //DebugTab.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 120, 215)); // original #0078D7
        DebugTab.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 165, 187));

    }
    //private void MeasureBP_Clicked(object sender, TappedRoutedEventArgs e)
    //{
    //    this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.MeasureBP));
    //}
    #endregion


    #region Functions to clickable Exception Log Tab
    private void ErrorLogTab_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        ErrorLogTab.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 0, 128)); // hover color
    }

    private void ErrorLogTab_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        //ErrorLogTab.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 120, 215)); // original #0078D7
        ErrorLogTab.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 165, 187));

    }

    #endregion

    #region Functions to clickable Debugging Tab
    private void MachineInOutBorder_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        MachineInOut.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 0, 128)); // hover color
    }

    private void MachineInOutBorder_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        //MachineInOut.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 120, 215)); // original #0078D7
        MachineInOut.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 165, 187));

    }
    //private void MeasureBP_Clicked(object sender, TappedRoutedEventArgs e)
    //{
    //    this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.MeasureBP));
    //}
    #endregion


    #region Functions to clickable Exception Log Tab
    private void TestHistoryTab_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        TestHistory.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 0, 128)); // hover color
    }

    private void TestHistoryTab_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        //TestHistory.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 120, 215)); // original #0078D7
        TestHistory.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 165, 187));

    }

    #endregion

    #region Functions to clickable Debugging Tab
    private void ChangePasswordBorder_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        ChangePassword.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 0, 128)); // hover color
    }

    private void ChangePasswordBorder_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        //ChangePassword.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 120, 215)); // original #0078D7
        ChangePassword.Background = new SolidColorBrush(Windows.UI.ColorHelper.FromArgb(255, 0, 165, 187));

    }
    //private void MeasureBP_Clicked(object sender, TappedRoutedEventArgs e)
    //{
    //    this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.MeasureBP));
    //}
    #endregion
}
