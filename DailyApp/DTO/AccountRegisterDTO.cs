using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.DTO
{
    public class AccountRegisterDTO:BindableBase
    {
        public string UserName { get; set; } = string.Empty;
        public string UserPassword { get; set; } = string.Empty;

        private string _UserEmail=string.Empty;

        public string UserEmail
        {
            get { return _UserEmail; }
            set { _UserEmail = value;
                RaisePropertyChanged();
            }
        }


        private string _ConfirmPassword=string.Empty;

        public string ConfirmPassword
        {
            get { return _ConfirmPassword; }
            set { _ConfirmPassword= value;
                RaisePropertyChanged();
            }
        }

    }
}
