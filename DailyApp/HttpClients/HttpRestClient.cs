using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.HttpClients
{
    public class HttpRestClient
    {
        private readonly RestClient Client;//客户端
        


        public HttpRestClient()
        {
            Client = new RestClient(AppConfig.ApiBaseUrl);
        }

        public ApiResponse<T> Execute<T>(ApiRequest apiRequest)
        {
            


            RestRequest request = new RestRequest(apiRequest.Route,apiRequest.Method);
            request.AddHeader("Content-Type", apiRequest.ContentType);

            if (apiRequest.Parameters != null)
            {
                //Json序列解析
                request.AddParameter("application/json", JsonConvert.SerializeObject(apiRequest.Parameters),ParameterType.RequestBody);
            }


            //Client.BaseUrl=new Uri(BaseUrl+apiRequest.Route);//组装请求
            var res= Client.Execute(request);
            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                //Json反序列化
                return JsonConvert.DeserializeObject<ApiResponse<T>>(res.Content);
            }
            return ApiResponse<T>.Fail($"请求失败,状态码:{res.StatusCode}");
        }
    }
}
