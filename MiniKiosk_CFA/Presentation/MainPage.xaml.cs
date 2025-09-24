namespace MiniKiosk_CFA.Presentation;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Imaging;
using MiniKiosk_CFA.Helpers; // Add this if not present
using Windows.Networking;
using Windows.Networking.Connectivity;
using System.Diagnostics;


public sealed partial class MainPage : Page
{

    #region Globally Declared 
    private static string tempLang = "";
    #endregion

    #region Contructor 
    public MainPage()
    {
        this.InitializeComponent();

        this.NavigationCacheMode = NavigationCacheMode.Disabled;   //Line will not create Intance Help to load Lang translation

        #region Function to Get IP and Display on Screen and stop Windows title show
        var ip = GetInternetConnectedIpAddress();
        IpAddressText.Text = ip;
        var window = Microsoft.UI.Xaml.Window.Current;
        if (window != null)
        {
            window.Title = ""; // or "Patient Kiosk"
        }
        #endregion
        #region Code to Set Language as per Selected Previously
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
        #endregion

    }

    #endregion

  
    #region Function to Get Current IP of Internet Connected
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
            ShowMessage("Failed to get IP", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Landing Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);

            return $"Error: {ex.Message}";
        }

        return "Not connected";
    }
    #endregion

    #region Function to Translate Hindi to English Vice-Versa
    private void UpdateTranslatedTexts()
    {
        try
        {
            patient_Kiosk.Text = Dictationary.Translate("patient_Kiosk");
            greeting.Text = Dictationary.Translate("greeting");
            enter_vital_bingo_ID.Text = Dictationary.Translate("enter_vital_bingo_ID");
            login.Content = Dictationary.Translate("login");
            T_C.Content = Dictationary.Translate("T_C");
            no_network.Text = Dictationary.Translate("no_network");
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
        catch(Exception ex)
        {
             ShowMessage("Failed to update text", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Home Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
        }
    }

    private void LanguageToggleButton_Click(object sender, RoutedEventArgs e)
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
            ShowMessage("Failed to update text", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Home Page";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
        }
    }

    #endregion

    #region  Button
    private async void HomeImage_Click(object sender, TappedRoutedEventArgs e)
    {
        ShowLoader(true);
        await Task.Delay(2000);
        ShowLoader(false);
        // Navigate to DashboardPage
        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Guest.GuestHomePage));
    }
    private async void ArrowImage_Click(object sender, TappedRoutedEventArgs e)
    {
        ShowLoader(true);
        await Task.Delay(2000);
        ShowLoader(false);
        var currentPageType = this.Frame.CurrentSourcePageType;
        this.Frame.Navigate(currentPageType);

    }
    private void ExitButton_Click(object sender, RoutedEventArgs e)
    {
        //MachineInOut.LogMachineEnd();



        // Close the main window
        var window = Microsoft.UI.Xaml.Window.Current;
        window.Close();
    }

    #endregion

    #region Loader Function
    private void ShowLoader(bool isVisible)
    {
        LoaderOverlay.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
    }
    #endregion
  
    #region Function to PID Login Button
    private async void PIDLogin(object sender, RoutedEventArgs e)
    {

        //await ShowOp();
        ShowLoader(true);
        await Task.Delay(2000);
        ShowLoader(false);
        if(PID.Text=="" || PID.Text == null)
        {
            await ShowMessage("Login Failed", "Please fill PatientID");
            return;
        }
        else
        {
            await ShowMessage("Login Failed", "Incorrect PatientID");
            return;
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

    #region Function to hit Login Button While Enter Click
    private async void TextBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
        {
            if (string.IsNullOrWhiteSpace(PID.Text))
            {
                await ShowMessage("Login Failed", "Please enter PatientID");
                return;  // Stop further execution if no PID
            }

            PIDLogin(login, new RoutedEventArgs());
        }
    }
    #endregion

    #region Admin Login Popup and Login
    private async void AdminImage_Click(object sender, TappedRoutedEventArgs e)
    {
        try
        {
            var dialog = new ContentDialog
            {
                Title = new TextBlock
                {
                    Text = "Admin Login",
                    Foreground = new SolidColorBrush(Microsoft.UI.Colors.White),
                    FontSize = 28,
                    FontWeight = Microsoft.UI.Text.FontWeights.Bold
                },

                IsPrimaryButtonEnabled = false,
                IsSecondaryButtonEnabled = false,
                XamlRoot = (this.Content as FrameworkElement)?.XamlRoot,
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(20),
                Background= "#B3376493"
            };

            // Create input fields
            var usernameBox = new TextBox
            {
                PlaceholderText = "Username",
                Margin = new Thickness(0, 30, 0, 10),
                Style = (Style)Application.Current.Resources["TextBoxRevealStyle"],
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10)
            };

            var passwordBox = new PasswordBox
            {
                PlaceholderText = "Password",
                Margin = new Thickness(0, 0, 0, 20),
                Style = (Style)Application.Current.Resources["TextBoxRevealStyle"],
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10)
            };

            // Track active input field
            Control activeInputBox = usernameBox;

            // Update active input field based on focus
            usernameBox.GotFocus += (s, e) => activeInputBox = usernameBox;
            passwordBox.GotFocus += (s, e) => activeInputBox = passwordBox;

            // Buttons grid
            var buttonGrid = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Stretch
            };
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var loginButton = new Button
            {
                Content = "Login",
                Background = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 165, 187)),
                Foreground = new SolidColorBrush(Microsoft.UI.Colors.White),

                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 10),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                CornerRadius = new CornerRadius(10)
            };
            Grid.SetColumn(loginButton, 1);

            var cancelButton = new Button
            {
                Content = "Cancel",
                Foreground = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 138, 43, 226)),
                //Background = new SolidColorBrush(Windows.UI.Colors.White),
                Background = new SolidColorBrush(Microsoft.UI.Colors.White),

                Padding = new Thickness(10, 5, 10, 5),
                HorizontalAlignment = HorizontalAlignment.Right
            };
            Grid.SetColumn(cancelButton, 2);

            buttonGrid.Children.Add(loginButton);
            buttonGrid.Children.Add(cancelButton);

            // Virtual keypad
            var keypad = new VirtualKeypad();

            // Handle virtual key input
            keypad.KeyPressed += (s, key) =>
            {
                if (activeInputBox is TextBox tb)
                    tb.Text += key;
                else if (activeInputBox is PasswordBox pb)
                    pb.Password += key;
            };

            keypad.BackspacePressed += (s, eArgs) =>
            {
                if (activeInputBox is TextBox tb && tb.Text.Length > 0)
                    tb.Text = tb.Text.Substring(0, tb.Text.Length - 1);
                else if (activeInputBox is PasswordBox pb && pb.Password.Length > 0)
                    pb.Password = pb.Password.Substring(0, pb.Password.Length - 1);
            };

            // Layout stack
            var stackPanel = new StackPanel { Spacing = 5 };
            stackPanel.Children.Add(usernameBox);
            stackPanel.Children.Add(passwordBox);
            stackPanel.Children.Add(keypad);
            stackPanel.Children.Add(loginButton);
            stackPanel.Children.Add(buttonGrid);

            dialog.Content = stackPanel;

            // Login click logic
            loginButton.Click += async (s, e) =>
            {
                string username = usernameBox.Text;
                string password = passwordBox.Password;
                UserModel userModel = new UserModel();

                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    var loginData = await LoadExceptionsAsync();
                    userModel.Username = loginData.Username;
                    userModel.Password = loginData.Password;
                }
                else
                {
                    var jsonFile = Path.Combine(AppContext.BaseDirectory, "Helpers", "ChangePassword.json");
                    string jsonContent = await File.ReadAllTextAsync(jsonFile);
                    userModel = JsonSerializer.Deserialize<UserModel>(jsonContent);
                }

                if (username == userModel.Username && password == userModel.Password)
                {
                    dialog.Hide();
                    ShowLoader(true);
                    await Task.Delay(2000);
                    ShowLoader(false);
                    this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.Pages.Admin.AdminHomePage));
                }
                else
                {
                    await ShowMessage("Login Failed", "Username or password did not match.");
                }
            };

            cancelButton.Click += (s, e) => dialog.Hide();

            usernameBox.Focus(FocusState.Programmatic); // Set default focus
            await dialog.ShowAsync();
        }
        catch (Exception ex)
        {
            await ShowMessage("Admin popup error", ex.Message);

            var exceptionEntry = new ExceptionModel
            {
                Timestamp = DateTime.Now.ToString(),
                Message = ex.Message,
                Module = "Admin Module Login Popup"
            };

            await ExceptionLogger.LogExceptionAsync(exceptionEntry);
        }
    }


    #endregion


    #region Window :: Get User Credentials from File Windows
    private async Task<UserModel> LoadExceptionsAsync()
    {
        try
        {
            string logPath = GetLogFilePath();
            if (File.Exists(logPath))
            {
                var json = await File.ReadAllTextAsync(logPath);
                var user = JsonSerializer.Deserialize<UserModel>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return user;
            }
            else
            {
                return null;
            }
        }
        catch (Exception ex)
        {
            await ShowMessage("Failed to Access Json", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Failed to load Data from File UserCredentials";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
            return null; 
        }
    }




    private  string GetLogFilePath()
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var exePath = AppContext.BaseDirectory;
                var projectRoot = Path.GetFullPath(Path.Combine(exePath, "..", "..", ".."));
                var helpersFolder = Path.Combine(projectRoot, "Helpers");
                return Path.Combine(helpersFolder, "ChangePassword.json");
            }
            else
            {
                string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                string configFolder = Path.Combine(home, ".minikiosk");
                Directory.CreateDirectory(configFolder); // Create if not exist
                return Path.Combine(configFolder, "ChangePassword.json");
            }
        }
        catch(Exception ex)
        {
             ShowMessage("Failed to Access Json", ex.Message);
            ExceptionModel exceptionEntry = new ExceptionModel();
            exceptionEntry.Timestamp = DateTime.Now.ToString();
            exceptionEntry.Message = ex.Message;
            exceptionEntry.Module = "Failed to get File Change Password";
            ExceptionLogger.LogExceptionAsync(exceptionEntry);
            return null; // ✅ Must return something
        }

    }

    #endregion






    private void TextBox_GotFocus(object sender, RoutedEventArgs e)
    {
        VirtualKeypad.Visibility = Visibility.Visible;
    }

    private void TextBox_LostFocus(object sender, RoutedEventArgs e)
    {
        // Optional: If you want to hide it automatically
        // VirtualKeypad.Visibility = Visibility.Collapsed;
    }

    private void Key_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Content is string key)
        {
            PID.Text += key;
        }
    }

    private void Backspace_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(PID.Text))
        {
            PID.Text = PID.Text.Substring(0, PID.Text.Length - 1);
        }
    }

    private void Done_Click(object sender, RoutedEventArgs e)
    {
        VirtualKeypad.Visibility = Visibility.Collapsed;
        // Optionally, move focus away
        FocusManager.TryMoveFocus(FocusNavigationDirection.Next);
    }



}
