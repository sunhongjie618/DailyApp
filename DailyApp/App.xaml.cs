using DailyApp.HttpClients;
using DailyApp.Service;
using DailyApp.ViewModels;
using DailyApp.ViewModels.Dialogs;
using DailyApp.Views;
using DailyApp.Views.Dialogs;
using Microsoft.Extensions.Configuration;
using RestSharp;
using System.Configuration;
using System.Data;
using System.Windows;

namespace DailyApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWin>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {


            containerRegistry.RegisterDialog<LoginUC, LoginUCViewModel>();
            //请求
            containerRegistry.GetContainer().Register<HttpRestClient>(made:Parameters.Of.Type<string>(serviceKey:"webUrl"));

            //导航页
            containerRegistry.RegisterForNavigation<HomeUC, HomeUCViewModel>();
            containerRegistry.RegisterForNavigation<MemoUC, MemoUCViewModel>();
            containerRegistry.RegisterForNavigation<WaitUC, WaitUCViewModel>();
            containerRegistry.RegisterForNavigation<SettingsUC, SettingsUCViewModel>();
            containerRegistry.RegisterForNavigation<PersonalUC, PersonalUCViewModel>();
            containerRegistry.RegisterForNavigation<SysSetUC>();
            containerRegistry.RegisterForNavigation<AboutUsUC>();


            containerRegistry.RegisterForNavigation<AddMemoUC, AddMemoUCViewModel>();
            containerRegistry.RegisterForNavigation<EditMemoUC, EditMemoUCViewModel>();

            //注册添加待办事项弹框(自定义)
            containerRegistry.RegisterForNavigation<AddWaitUC, AddWaitUCViewModel>();
            //注册修改待办事项
            containerRegistry.RegisterForNavigation<EditWaitUC,EditWaitUCViewModel>();

            //自定义对话框服务
            containerRegistry.Register<DialogHostService>();

        }
        //初始化
        protected override void OnInitialized()
        {

            _ = Task.Run(async () =>
            {
                try
                {
                    var client = Container.Resolve<HttpRestClient>();
                    client.Execute<string>(new ApiRequest
                    {
                        Route = "Auth/health",
                        Method = Method.GET
                    });

                }
                catch
                {

                }
            });


            var dialog = Container.Resolve<IDialogService>();
            dialog.ShowDialog("LoginUC", callback =>
            {
                if (callback.Result != ButtonResult.OK)
                {
                    Environment.Exit(0);
                    return;
                }

                //可以使用Window.Loaded+=....
                var mainVM= App.Current.MainWindow.DataContext as MainWinViewModel;//主界面的数据上下文
                if (mainVM != null)
                {
                    string name= callback.Parameters.GetValue<string>("LoginName");
                    string userEmail = callback.Parameters.GetValue<string>("UserEmail");

                    mainVM.UserEmail = userEmail;
                    mainVM.SetDefaultNav(name);
                    
                }
                

                base.OnInitialized();

            });

        }
    }

}
