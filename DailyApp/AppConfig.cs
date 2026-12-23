using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp
{
    public static class AppConfig
    {
        //读取配置文件中的后端APi地址
        public static string ApiBaseUrl { get; private set; }

        static AppConfig()
        {

                var builder = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

                IConfiguration config = builder.Build();
                ApiBaseUrl = config["ApiSettings:BaseUrl"];

        }
    }
}
