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

// The User Control item template is documented at https://go.microsoft.com/fwlink/?LinkId=234236

namespace MiniKiosk_CFA.Presentation;
//public sealed partial class VirtualKeypad : UserControl
//{
//    public VirtualKeypad()
//    {
//        this.InitializeComponent();
//    }
//}


public sealed partial class VirtualKeypad : UserControl
{
    public event EventHandler<string> KeyPressed;
    public event EventHandler BackspacePressed;
    public event EventHandler DonePressed;

    public VirtualKeypad()
    {
        this.InitializeComponent();
    }

    private void Key_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Content is string key)
        {
            KeyPressed?.Invoke(this, key);
        }
    }

    private void Backspace_Click(object sender, RoutedEventArgs e)
    {
        BackspacePressed?.Invoke(this, EventArgs.Empty);
    }

    private void Done_Click(object sender, RoutedEventArgs e)
    {
        DonePressed?.Invoke(this, EventArgs.Empty);
    }
}
