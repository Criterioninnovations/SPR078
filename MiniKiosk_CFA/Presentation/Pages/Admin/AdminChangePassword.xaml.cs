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
using Windows.Foundation;
using Windows.Foundation.Collections;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace MiniKiosk_CFA.Presentation.Pages.Admin
{


    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class AdminChangePassword : Page
	{
        private Control activeInputControl; // can be TextBox or PasswordBox
        private TextBox activeTextBox;


        public AdminChangePassword()
		{
			this.InitializeComponent();
		}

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

        #region Loader Function
        private void ShowLoader(bool isVisible)
        {
            LoaderOverlay.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
        }
        #endregion

        #region Change Password Button Click
        private async void ChangePasswordButton_(object sender, RoutedEventArgs e)
        {
            ShowLoader(true);
            await Task.Delay(2000);
            ShowLoader(false);
            try
            {
                string logPath = GetLogFilePath();

                if (File.Exists(logPath))
                {
                    var json = await File.ReadAllTextAsync(logPath);

                    UserModel? user = JsonSerializer.Deserialize<UserModel>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    string OldPwd = OldPassword.Text;
                    if (OldPwd == user.Password)
                    {
                        user.Password = NewPassword.Text;

                        string updatedJson = JsonSerializer.Serialize(user, new JsonSerializerOptions
                        {
                            WriteIndented = true // Optional, makes JSON more readable
                        });

                        await File.WriteAllTextAsync(logPath, updatedJson);
                        await ShowMessage("Password Updated", "Password changed successfully.");
                        this.Frame.Navigate(typeof(MiniKiosk_CFA.Presentation.MainPage));

                    }
                    else
                    {
                        await ShowMessage("Password Update Failed", "Old Password doen't Matched.");
                    }

                    if (user != null)
                    {
                        Console.WriteLine($"Username: {user.Username}, Password: {user.Password}");
                    }
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                await ShowMessage("Failed to Change Password", ex.Message);
                ExceptionModel exceptionEntry = new ExceptionModel();
                exceptionEntry.Timestamp = DateTime.Now.ToString();
                exceptionEntry.Message = ex.Message;
                exceptionEntry.Module = "Admin Module Change Password Page";
                ExceptionLogger.LogExceptionAsync(exceptionEntry);
            }
        }


        #endregion

        #region Function to Get File Path for Windows and Linux
        private string GetLogFilePath()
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
                var jsonFile = Path.Combine(AppContext.BaseDirectory, "Helpers", "ChangePassword.json");
                return jsonFile;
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


        private void Key_Click(object sender, RoutedEventArgs e)
        {
            if (activeTextBox == null)
                return;

            var button = sender as Button;
            var key = button?.Content?.ToString();

            if (!string.IsNullOrEmpty(key))
            {
                int caretIndex = activeTextBox.SelectionStart;
                activeTextBox.Text = activeTextBox.Text.Insert(caretIndex, key);
                activeTextBox.SelectionStart = caretIndex + key.Length;
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            activeTextBox = sender as TextBox;
            VirtualKeypad.Visibility = Visibility.Visible;
        }
        private void Done_Click(object sender, RoutedEventArgs e)
        {
            VirtualKeypad.Visibility = Visibility.Collapsed;
            activeTextBox?.Focus(FocusState.Programmatic); // Optional
            activeTextBox = null;
        }
        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (activeTextBox == null || string.IsNullOrEmpty(activeTextBox.Text))
                return;

            int caretIndex = activeTextBox.SelectionStart;

            if (caretIndex > 0)
            {
                activeTextBox.Text = activeTextBox.Text.Remove(caretIndex - 1, 1);
                activeTextBox.SelectionStart = caretIndex - 1;
            }
        }
       
        private void KeyButton_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            // Mark event handled to prevent focus change
            e.Handled = true;
        }
   

    }
}
