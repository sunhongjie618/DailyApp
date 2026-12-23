using DailyApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.ViewModels
{
    public class SettingsUCViewModel:BindableBase
    {
		private List<LeftMenuInfo> _LeftMenuList;
        private readonly IRegionManager RegionManager;

        public List<LeftMenuInfo> LeftMenuList
        {
			get { return _LeftMenuList; }
			set { _LeftMenuList = value;
                RaisePropertyChanged();
            }
		}

        public SettingsUCViewModel(IRegionManager regionManager)
        {
            CreateMenu();
            RegionManager = regionManager;
            NavigateCmm = new DelegateCommand<LeftMenuInfo>(Navigate);
        }

        public DelegateCommand<LeftMenuInfo> NavigateCmm { get; set; }//导航命令

        private void Navigate(LeftMenuInfo menu)
        {
            if (menu == null || string.IsNullOrEmpty(menu.ViewName)) return;
            RegionManager.Regions["SettingRegion"].RequestNavigate(menu.ViewName);
        }


        //静态的菜单数据
        private void CreateMenu()
        {
            LeftMenuList = new List<LeftMenuInfo>();
            LeftMenuList.Add(new LeftMenuInfo() { Icon = "Palette", MenuName = "个性化", ViewName = "PersonalUC" });
            LeftMenuList.Add(new LeftMenuInfo() { Icon = "Cog", MenuName = "系统设置", ViewName = "SysSetUC" });
            LeftMenuList.Add(new LeftMenuInfo() { Icon = "Information", MenuName = "关于更多", ViewName = "AboutUsUC" });
        }

    }
}
