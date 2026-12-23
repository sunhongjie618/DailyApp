using DailyApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace DailyApp.ViewModels
{
    public class MainWinViewModel:BindableBase
    {
        private  IRegionNavigationJournal _journal;//区域导航日志
        private readonly IEventAggregator _eventAggregator;
        //用于判断是否需要同步修改菜单选中项,解决导航记录多次产生,导航与菜单项不匹配的问题
        private bool _isNavigated;




        public MainWinViewModel(IRegionManager regionManager, IEventAggregator eventAggregator)
        {
            LeftMenuList = new List<LeftMenuInfo>();
            CreateMenu();
            RegionManager = regionManager;
            _eventAggregator = eventAggregator;


            RegionManager.Regions.CollectionChanged += Regions_CollectionChanged;
            


            _eventAggregator.GetEvent<MessageEvent3>().Subscribe(index =>
            {
                menuSelectedIndex = index;
            });


            //导航命令
            NavigateCmm = new DelegateCommand<LeftMenuInfo>(Navigate);
            ForwardCmm = new DelegateCommand(() =>
            {
                if(_journal != null && _journal.CanGoForward)
                {
                    _journal.GoForward();
                }
            });
            BackCmm = new DelegateCommand(() =>
            {
                if (_journal != null && _journal.CanGoBack)
                {
                    _journal.GoBack();
                }
            });
        }

        private void Regions_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (IRegion region in e.NewItems)
                {
                    if (region.Name == "MainViewRegion")
                    {
                        // 区域已创建，订阅导航完成事件
                        region.NavigationService.Navigated += NavService_Navigated;
                        // 只注册一次，之后移除监听
                        RegionManager.Regions.CollectionChanged -= Regions_CollectionChanged;
                        break;
                    }
                }
            }
        }

        private void NavService_Navigated(object? sender, RegionNavigationEventArgs e)
        {
            string viewName = e.Uri.OriginalString;
            int targetIndex = viewName switch
            {
                "HomeUC" => 0,
                "WaitUC" => 1,
                "MemoUC" => 2,
                "SettingsUC"=>3,
                _ => 0
            };

            if (menuSelectedIndex != targetIndex)
            {
                _isNavigated = true;

                menuSelectedIndex = targetIndex;

                _isNavigated = false;
            }

        }

        private List<LeftMenuInfo> _LeftMenuList;

		public List<LeftMenuInfo> LeftMenuList
        {
			get { return _LeftMenuList; }
			set { _LeftMenuList = value; }
		}


        //静态的菜单数据
        private void CreateMenu()
        {
            LeftMenuList.Add(new LeftMenuInfo() { Icon = "Home", MenuName = "首页", ViewName = "HomeUC" });
            LeftMenuList.Add(new LeftMenuInfo() { Icon = "NotebookOutline", MenuName = "代办事项", ViewName = "WaitUC" });
            LeftMenuList.Add(new LeftMenuInfo() { Icon = "NotebookPlus", MenuName = "备忘录", ViewName = "MemoUC" });
            LeftMenuList.Add(new LeftMenuInfo() { Icon = "Cog", MenuName = "设置", ViewName = "SettingsUC" });
        }

        #region 区域导航服务块

        //区域+导航实现导航功能
        private readonly IRegionManager RegionManager;

        public DelegateCommand<LeftMenuInfo> NavigateCmm { get; set; }//导航命令
        public DelegateCommand ForwardCmm { get; set; }//前进命令
        public DelegateCommand BackCmm { get; set; }//后退命令

        private void Navigate(LeftMenuInfo menu)
        {
            if (_isNavigated) return;

            if (menu == null || string.IsNullOrEmpty(menu.ViewName)) return;

            RegionManager.Regions["MainViewRegion"].RequestNavigate(menu.ViewName,ExeNav);
        }

        private void ExeNav(NavigationResult result)
        {
            _journal = result.Context.NavigationService.Journal;
        }

        //设置默认导航
        public void SetDefaultNav(string loginName)
        {
            NavigationParameters paras = new NavigationParameters();
            paras.Add("LoginName", loginName);
            RegionManager.Regions["MainViewRegion"].RequestNavigate("HomeUC", ExeNav,paras);
        }

        #endregion

        private int _menuSelectedIndex;

        public int menuSelectedIndex
        {
            get { return _menuSelectedIndex; }
            set { _menuSelectedIndex = value;
                RaisePropertyChanged();
            }
        }

        #region 接收用户邮箱账号(后期可以加入JWT验证)

        private string _UserEmail;

        public string UserEmail
        {
            get { return _UserEmail; }
            set { _UserEmail = value; }
        }


        #endregion
    }
}
