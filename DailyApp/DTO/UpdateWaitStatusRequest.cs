using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.DTO
{
    public class UpdateWaitStatusRequest
    {
        public int WaitId { get; set; }
        public int Status { get; set; }
    }
}
