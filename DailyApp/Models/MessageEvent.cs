using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.Models
{
    //发布订阅信息(登录界面用于返回密码错误,填写信息不能为空)
    public class MessageEvent:PubSubEvent<string>
    {

    }
}
