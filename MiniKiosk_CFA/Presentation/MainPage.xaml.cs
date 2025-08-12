namespace MiniKiosk_CFA.Presentation;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Microsoft.UI.Xaml.Input;
using MiniKiosk_CFA.Helpers; // Add this if not present
using Windows.Networking;
using Windows.Networking.Connectivity;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Imaging;


public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();

        var ip = GetInternetConnectedIpAddress();
        IpAddressText.Text = ip;


        var window = Microsoft.UI.Xaml.Window.Current;
        if (window != null)
        {
            window.Title = ""; // or "Patient Kiosk"
        }

    }


    private string GetInternetConnectedIpAddress()
    {
        try
        {
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus == OperationalStatus.Up &&
                    (ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ||
                     ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet))
                {
                    var ipProps = ni.GetIPProperties();

                    // Check for default IPv4 gateway
                    if (ipProps.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork))
                    {
                        foreach (UnicastIPAddressInformation ip in ipProps.UnicastAddresses)
                        {
                            if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                            {
                                return ip.Address.ToString();
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }

        return "Not connected";
    }


    private void UpdateTranslatedTexts()
    {
        patient_Kiosk.Text = Dictationary.Translate("patient_Kiosk");
        greeting.Text = Dictationary.Translate("greeting");
        enter_vital_bingo_ID.Text = Dictationary.Translate("enter_vital_bingo_ID");
        login.Content = Dictationary.Translate("login");
        T_C.Content = Dictationary.Translate("T_C");
        no_network.Text = Dictationary.Translate("no_network");
    }

    private void LanguageToggleButton_Click(object sender, RoutedEventArgs e)
    {
        if (LanguageToggleButton.Content.ToString() == "हिन्दी")
        {
            Dictationary.SetLanguage("hi");
            UpdateTranslatedTexts();
            LanguageToggleButton.Content = "English";
        }
        else
        {
            Dictationary.SetLanguage("en");
            UpdateTranslatedTexts();
            LanguageToggleButton.Content = "हिन्दी";
        }
    }


    private async void HomeImage_Click(object sender, TappedRoutedEventArgs e)
    {
        ShowLoader(true);
        await Task.Delay(3000);
        ShowLoader(false);
        // Navigate to DashboardPage
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.HomePage));
    }

    private void ShowLoader(bool isVisible)
    {
        LoaderOverlay.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
    }

}
