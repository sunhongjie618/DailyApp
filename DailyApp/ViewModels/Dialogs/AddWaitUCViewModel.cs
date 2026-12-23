using DailyApp.DTO;
using DailyApp.Models;
using DailyApp.Service;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.ViewModels.Dialogs
{
    public class AddWaitUCViewModel : BindableBase,IDialogHostAware
    {
        //public string Title { get; set; } = "添加待办事项";
        //public DialogCloseListener RequestClose { get; set; }

        //public bool CanCloseDialog()
        //{
        //    return true;
        //}

        ////关闭时触发
        //public void OnDialogClosed()
        //{

        //}

        ////打开时触发
        //public void OnDialogOpened(IDialogParameters parameters)
        //{

        //}
        private readonly IEventAggregator aggregator;

        public AddWaitUCViewModel(IEventAggregator _aggregator)
        {
            CancelCommand = new DelegateCommand(Cancel);

            SaveCommand=new DelegateCommand(Save);

            aggregator = _aggregator;
        }


        public DelegateCommand SaveCommand { get ; set ; }
        public DelegateCommand CancelCommand { get ; set ; }

        private void Cancel()
        {
            if (DialogHost.IsDialogOpen("RootDialog"))
            {
                DialogHost.Close("RootDialog",new DialogResult(ButtonResult.No));
            }
        }

        private void Save()
        {
            if (string.IsNullOrEmpty(WaitInfoDTO.Title) || string.IsNullOrEmpty(WaitInfoDTO.Content))
            {
                aggregator.GetEvent<MessageEvent2>().Publish("信息不能为空");
                return;
            }

            if (DialogHost.IsDialogOpen("RootDialog"))
            {
                DialogParameters paras = new DialogParameters();
                paras.Add("AddWaitItem",WaitInfoDTO);
                var result = new DialogResult
                {
                    Result = ButtonResult.OK,
                    Parameters = paras
                };
               
                DialogHost.Close("RootDialog",result);
                
            }

        }

        //打开弹框时执行
        public void OnDialogOpening(IDialogParameters parameters)
        {
            WaitInfoDTO = new WaitInfoDTO();
        }


        private WaitInfoDTO _WaitInfoDTO;

        public WaitInfoDTO WaitInfoDTO
        {
            get { return _WaitInfoDTO; }
            set { _WaitInfoDTO = value;
                RaisePropertyChanged();
            }
        }




    }
}
