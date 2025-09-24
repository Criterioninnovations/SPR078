using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniKiosk_CFA.Models;
public class PatientModel
{
    public int Height { get; set; }
    public int Weight { get; set; }
    public int BMI { get; set; }
    public int pulserate { get; set; }
    public string BP { get; set; }
    public int SPO2 { get; set; }
    public int Body_Fat { get; set; }
    public int BMR { get; set; }
    public int Body_Water { get; set; }
    public DateTime CurrentDateTime { get; set; }
}
