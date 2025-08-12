using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniKiosk_CFA.Helpers
{
    public static class Dictationary
    {
        private static string _currentLanguage = "en";

        private static readonly Dictionary<string, string> EnglishWords = new()
        {
            { "greeting", "Welcome to Patient Kiosk" },
            { "exit", "Exit" },
            { "submit", "Submit" },
            { "enter_vital_bingo_ID", "Enter Reference ID from Vital BINGO" },
            { "T_C", "Terms & Conditions" },
            { "login", "Login" },
            { "welcome", "Welcome" },
            { "patient_Kiosk", "Patient Kiosk" },
            { "no_network", "No Network" },
        };

        private static readonly Dictionary<string, string> HindiWords = new()
        {
            { "greeting", "रोगी कियोस्क में आपका स्वागत है" },
            { "exit", "बाहर जाएं" },
            { "submit", "जमा करें" },
            { "enter_vital_bingo_ID", "Vital BINGO से संदर्भ आईडी दर्ज करें" },
            { "T_C", "नियम एवं शर्तें" },
            { "login", "लॉगिन करें" },
            { "welcome", "स्वागत है" },
            { "patient_Kiosk", "रोगी कियॉस्क" },
            { "no_network", "कोई नेटवर्क नहीं" },
        };

        public static void SetLanguage(string langCode)
        {
            _currentLanguage = langCode;
        }

        public static string Translate(string key)
        {
            return _currentLanguage switch
            {
                "hi" => HindiWords.TryGetValue(key, out var val) ? val : key,
                _ => EnglishWords.TryGetValue(key, out var val) ? val : key,
            };
        }
    }
}
