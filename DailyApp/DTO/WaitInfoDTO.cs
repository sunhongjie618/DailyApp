using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.DTO
{
    //代办事项DTO
    public class WaitInfoDTO:BindableBase
    {
        public int WaitId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        //0-待办 1-已完成

        private int _Status;

        public int Status
        {
            get { return _Status; }
            set { _Status = value;
                RaisePropertyChanged();
            }
        }

        public string BackColor { get
            {
                return Status == 0 ? "#1E90FF" : "#3CB371";
            } 
        }
        public string UserEmail { get; set; }

    }
}
