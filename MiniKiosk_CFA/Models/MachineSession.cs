using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace MiniKiosk_CFA.Models
{
    public class MachineSession
    {
        public DateTime MachineStart { get; set; }
        public DateTime? MachineEnd { get; set; }

        public DateTime? LastHeartbeatUpdate { get; set; }
    }

    public class UsageModel
    {
        public DateTime MachineStart { get; set; }
        public DateTime LastHeartbeatUpdate { get; set; }

       

    }

}
