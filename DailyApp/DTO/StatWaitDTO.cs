using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.DTO
{
    internal class StatWaitDTO
    {
        //接收API数据
        public int TotalCount { get; set; }
        public int FinishCount { get; set; }
        public string FinishPercent { get; set; }
    }
}
