using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.DTO
{
    public class RegisterResponse
    {
        public long UserId { get; set; }
        public string Result { get; set; }
        public string UserName { get; set; }
    }
}
