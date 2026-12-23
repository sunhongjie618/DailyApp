using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.HttpClients
{
    //请求模型
    public class ApiRequest
    {
        //请求地址/api路由地址
        public string Route { get; set; }
        //请求方式(get/post/delete/put)

        public Method Method { get; set; }

        //请求参数
        public object Parameters { get; set; }
        //发送的是什么数据类型
        public string ContentType { get; set; }
    }
}
