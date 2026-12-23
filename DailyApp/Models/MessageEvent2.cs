using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.Models
{
    //添加、编辑待办事项时弹出消息提示
    public class MessageEvent2 : PubSubEvent<string>
    {
    }
}
