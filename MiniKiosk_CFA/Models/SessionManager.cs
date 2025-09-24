using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniKiosk_CFA.Models;
public static class SessionManager
{
    public static string CurrentLanguage { get; set; } = "en";
    public static string SPO2 { get; set; } = "0";
    public static string Height { get; set; } = "0";
    public static string Weight { get; set; } = "0";
    public static string BMI { get; set; } = "0";
    public static string BP { get; set; } = "0";
    public static string Pulse_Rate { get; set; } = "0";

}
