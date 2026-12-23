using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.DTO
{
    class AddWaitInfoResponse
    {
        public int WaitId { get; set; }
        public string Result { get; set; }
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }
}
