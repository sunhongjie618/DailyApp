using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.Models
{
    public class StatPanelInfo:BindableBase
    {
        //统计项图标
        public string Icon { get; set; }
        //统计项名称
        public string ItemName { get; set; }
        //统计结果

        private string _Result;

        public string Result
        {
            get { return _Result; }
            set { _Result = value;
                RaisePropertyChanged();
            }
        }

        //背景颜色
        public string BackColor { get; set; }
        //跳转页面
        public string? ViewName { get; set; }
    }
}
