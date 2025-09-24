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
            { "GuestLogin", "Continue as Guest" },
            { "hello", "Hello" },
            { "measure_vitals", "Measure Vitals" },
            { "plz_click_to_measure_vitals", "Please click here to measure your vitals" },
            { "height", "Height" },
            { "weight", "Weight" },
            { "bmi", "BMI" },
            { "bp", "BP" },
            { "pulse_rate", "Pulse Rate" },
            { "please_select_below_toStart", "Please Select any vital below to start measuring" },
            { "height2", " Height" },
            { "weight2", " Weight" },
            { "bmi2", " BMI2" },
            { "pulse_rate2", " Pulse Rate" },
            { "bp2", " BP" },
            { "spo2", " SPO2" },
            { "bodyfat", " Body Fat(%)" },
            { "bmr", " BMR (Kcal)" },
            { "body_water", " Body Water (Liter)" },

            { "please_take_off_shoes", "Please take off your shoes and stand on the machine" },
            { "legs_straight_arms_side", "Legs straight, arms at sides and shoulders at level." },
            { "look_straight_ahead", "Look straight ahead, keeping the line of sight parallel to the screen." },
            { "your_height_is", "Your height is:" },
            { "your_weight_is", "Your weight is:" },
            { "your_bmi_is", "Your BMI is:" },

            { "please_sure_temp_of_hand", "Please sure the temperature of your hand is nornal" },
            { "before_apply_keep_body_relax", "Before applying the pulse oximeter,keep your body relaxed." },
            { "insert_your_index_finger", "Insert your index or middle finger into the pulse oximeter" },
            { "hold_finger_still", "Hold finger still and below level of heart" },
            { "keep_hand_steady", "Keep your hand steady" },
            { "your_spo2_is", "Your SPO2 is:" },
            { "your_pulse_rate_is", "Your Pulse Rate is:" },


            { "make_sure_arm_support", "Make sure the arm support is in the correct position" },
            { "tighten_the_cuff", "Tighten the cuffs" },
            { "press_the_start_button_on_bp", "Press the start button on the BP machine and remain still." },
            { "your_bp_is", "Your Blood Pressure(sys/dia):" },
            { "place_cuff_one_inch_above", "Place the cuff one inch above the bend of the elbow" },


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
            { "GuestLogin", "अतिथि के रूप में जारी रखें" },
            { "hello", "नमस्ते..!" },
            { "measure_vitals", "जीवन शक्ति को मापें" },
            { "plz_click_to_measure_vitals", "कृपया अपने महत्वपूर्ण अंगों को मापने के लिए यहां क्लिक करें" },
            { "height", "ऊंचाई" },
            { "weight", "वज़न" },
            { "bmi", "बीएमआई" },
            { "bp", "बीपी" },
            { "pulse_rate", "नब्ज़ दर" },
            { "please_select_below_toStart", "माप शुरू करने के लिए कृपया नीचे दिए गए किसी भी महत्वपूर्ण का चयन करें" },

            { "weight2", " वज़न" },
            { "height2", " ऊंचाई" },
            { "bmi2", " बीएमआई" },
            { "pulse_rate2", " नब्ज़ दर" },
            { "bp2", " बीपी" },
            { "spo2", " SPO2" },
            { "bodyfat", " शरीर की चर्बी(%)" },
            { "bmr", " बीएमआर (Kcal)" },
            { "body_water", " शरीर का पानी (Liter)" },


            { "please_take_off_shoes", "कृपया अपने जूते उतारें और मशीन पर खड़े हो जाएं" },
            { "legs_straight_arms_side", "पैर सीधे, हाथ बगल में और कंधे एक सीध में।" },
            { "look_straight_ahead", "सीधे आगे देखें, दृष्टि रेखा को स्क्रीन के समानांतर रखें।" },
            { "your_height_is", "आपकी ऊंचाई है:" },
            { "your_weight_is", "आपका वजन है:" },
            { "your_bmi_is", "बीएमआई है:" },

            { "please_sure_temp_of_hand", "कृपया सुनिश्चित करें कि आपके हाथ का तापमान सामान्य है" },
            { "before_apply_keep_body_relax", "पल्स ऑक्सीमीटर लगाने से पहले अपने शरीर को आराम की स्थिति में रखें।" },
            { "insert_your_index_finger", "अपनी तर्जनी या मध्यमा उंगली को पल्स ऑक्सीमीटर में डालें" },
            { "hold_finger_still", "उंगली को स्थिर रखें और हृदय के स्तर से नीचे रखें" },
            { "keep_hand_steady", "अपना हाथ स्थिर रखें" },
            { "your_spo2_is", "आपका SPO2 है:" },
            { "your_pulse_rate_is", "आपकी नाड़ी दर है:" },


            { "make_sure_arm_support", "सुनिश्चित करें कि बांह का सहारा सही स्थिति में है" },
            { "tighten_the_cuff", "कफ कसें" },
            { "press_the_start_button_on_bp", "बीपी मशीन पर स्टार्ट बटन दबाएं और स्थिर रहें।" },
            { "your_bp_is", "आपका रक्तचाप(sys/dia):" },
            { "place_cuff_one_inch_above", "कफ को कोहनी के मोड़ से एक इंच ऊपर रखें" },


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
