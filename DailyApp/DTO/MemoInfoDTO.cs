using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.DTO
{
    public class MemoInfoDTO:BindableBase
    {
        //备忘录DTO
        public int MemoId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }

        public string UserEmail { get; set; } = string.Empty;
    }
}
