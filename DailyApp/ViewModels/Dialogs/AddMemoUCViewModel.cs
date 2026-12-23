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
    public class AddMemoUCViewModel:IDialogHostAware
    {
        private readonly IEventAggregator aggregator;

        public AddMemoUCViewModel(IEventAggregator _aggregator)
        {
            CancelCommand = new DelegateCommand(Cancel);

            SaveCommand = new DelegateCommand(Save);

            aggregator = _aggregator;
        }


        public DelegateCommand SaveCommand { get; set; }
        public DelegateCommand CancelCommand { get; set; }

        private void Cancel()
        {
            if (DialogHost.IsDialogOpen("RootDialog"))
            {
                DialogHost.Close("RootDialog", new DialogResult(ButtonResult.No));
            }
        }

        private void Save()
        {
            if (string.IsNullOrEmpty(MemoInfoDTO.Title) || string.IsNullOrEmpty(MemoInfoDTO.Content))
            {
                aggregator.GetEvent<MessageEvent2>().Publish("信息不能为空");
                return;
            }

            if (DialogHost.IsDialogOpen("RootDialog"))
            {
                DialogParameters paras = new DialogParameters();
                
                paras.Add("AddMemoItem", MemoInfoDTO);
                var result = new DialogResult
                {
                    Result = ButtonResult.OK,
                    Parameters = paras
                };
                DialogHost.Close("RootDialog", result);
            }

        }

        //打开弹框时执行
        public void OnDialogOpening(IDialogParameters parameters)
        {

        }

        public MemoInfoDTO MemoInfoDTO { get; set; } = new MemoInfoDTO();
    }
}
