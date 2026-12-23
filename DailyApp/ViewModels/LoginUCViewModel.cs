using DailyApp.DTO;
using DailyApp.HttpClients;
using DailyApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;

namespace DailyApp.ViewModels
{
    public class LoginUCViewModel : BindableBase,IDialogAware
    {
        private readonly HttpRestClient _httpRestClient;
        private readonly IEventAggregator aggregator;
        private LoginResponse loginResponse=new LoginResponse();

        public string Title { get; set; } = "我是登录窗口";
        public DialogCloseListener RequestClose { get; }

        public DelegateCommand LoginCmm { get; set; }
        public DelegateCommand RegisterCmm { get; set; }

        public LoginUCViewModel(HttpRestClient httpRestClient, IEventAggregator _aggregator)
        {
            LoginCmm = new DelegateCommand(Login);
            ShowRegisterCmm = new DelegateCommand(ShowRegister);
            BackLoginCmm = new DelegateCommand(BackLogin);
            RegisterCmm = new DelegateCommand(Register);
            ShowRetrievePwdCmm = new DelegateCommand(ShowRetrieve);

            AccountRegisterDTO = new AccountRegisterDTO();
            loginRequest = new LoginRequest();
            _httpRestClient = httpRestClient;
            aggregator = _aggregator;   
        }

        #region 登录
        //登录方法
        private void Login()
        {
            if (string.IsNullOrEmpty(loginRequest.UserEmail))
            {
                aggregator.GetEvent<MessageEvent>().Publish("邮箱账号不能为空");
                return;
            }
            if (string.IsNullOrEmpty(loginRequest.UserPassword))
            {
                aggregator.GetEvent<MessageEvent>().Publish("密码不能为空!");
                return;
            }
            //调用api
            ApiRequest apiRequest = new ApiRequest();
            apiRequest.Method = RestSharp.Method.POST;
            apiRequest.Route = "Auth/login";
            apiRequest.Parameters = loginRequest;
            ApiResponse<LoginResponse> response = _httpRestClient.Execute<LoginResponse>(apiRequest);
            if (response.Message == "账号或密码错误!")
            {
                aggregator.GetEvent<MessageEvent>().Publish(response.Message);
                loginRequest = new LoginRequest();
                return;
            }
            if (response.Code == 200)
            {
                if (response.Data != null)
                {
                    loginResponse = response.Data;
                    DialogParameters paras = new DialogParameters();
                    paras.Add("LoginName", loginResponse.UserName);
                    paras.Add("UserEmail", loginResponse.UserEmail);

                    aggregator.GetEvent<MessageEvent>().Publish(response.Message + "欢迎!" + loginResponse.UserName);
                    RequestClose.Invoke(paras,ButtonResult.OK);
                }
                
            }
        }
        #endregion

        #region 注册
        //注册
        private void Register()
        {
            if (string.IsNullOrEmpty(AccountRegisterDTO.UserName))
            {
                aggregator.GetEvent<MessageEvent>().Publish("信息不全!");
                return;
            }
            if (string.IsNullOrEmpty(AccountRegisterDTO.UserEmail))
            {
                aggregator.GetEvent<MessageEvent>().Publish("邮箱账号不能为空!");

                return;
            }
            if (string.IsNullOrEmpty(AccountRegisterDTO.UserPassword))
            {
                aggregator.GetEvent<MessageEvent>().Publish("密码不能为空!");

                return;
            }
            if (string.IsNullOrEmpty(AccountRegisterDTO.ConfirmPassword))
            {
                aggregator.GetEvent<MessageEvent>().Publish("二次密码不能为空!");

                return;
            }
            if (AccountRegisterDTO.UserPassword!=AccountRegisterDTO.ConfirmPassword)
            {
                aggregator.GetEvent<MessageEvent>().Publish("两次密码不一致!");


                return;
            }

            //调用Api
            ApiRequest apiRequest = new ApiRequest();
            apiRequest.Method = RestSharp.Method.POST;
            apiRequest.Route = "Auth/register";
            apiRequest.Parameters = AccountRegisterDTO;

            ApiResponse<RegisterResponse> response = _httpRestClient.Execute<RegisterResponse>(apiRequest);
            if (response.Message == "账号已存在")
            {
                aggregator.GetEvent<MessageEvent>().Publish(response.Message);
            }
            if (response.Code == 200)
            {
                aggregator.GetEvent<MessageEvent>().Publish(response.Message);
                SelectedIndex = 0;
                Clear();
            }
            else
            {
                Clear();
                aggregator.GetEvent<MessageEvent>().Publish(response.Message);

            }

        }
        #endregion

        private void Clear()
        {
            AccountRegisterDTO = new AccountRegisterDTO();
        }


        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {
            
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
            
        }


        //显示内容的索引
        private int _SelectedIndex;

        public int SelectedIndex
        {
            get { return _SelectedIndex; }
            set { _SelectedIndex = value;
                RaisePropertyChanged();
            }
        }

        public DelegateCommand ShowRegisterCmm { get; set; }

        private void ShowRegister()
        {
            SelectedIndex = 1;
        }


        public DelegateCommand BackLoginCmm { get; set; }

        private void BackLogin()
        {
            SelectedIndex = 0;
            Clear();
        }

        public DelegateCommand ShowRetrievePwdCmm { get; set; }
        private void ShowRetrieve()
        {
            SelectedIndex = 2;
        }


        private AccountRegisterDTO _AccountRegisterDTO;

        public AccountRegisterDTO AccountRegisterDTO
        {
            get { return _AccountRegisterDTO; }
            set
            {
                _AccountRegisterDTO = value;
                RaisePropertyChanged();
            }
        }


        private LoginRequest _loginRequest;

        public LoginRequest loginRequest
        {
            get { return _loginRequest; }
            set { _loginRequest = value;
                RaisePropertyChanged();
            }
        }




    }
}
