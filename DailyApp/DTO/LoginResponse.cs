using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.DTO
{
    public class LoginResponse
    {
        public long UserId { get; set; }
        public string Result { get; set; }
        public string UserEmail { get; set; }
        public string UserName { get; set; }
    }
}
