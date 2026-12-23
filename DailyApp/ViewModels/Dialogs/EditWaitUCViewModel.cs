using DailyApp.DTO;
using DailyApp.Models;
using DailyApp.Service;
using DryIoc;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyApp.ViewModels.Dialogs
{
    public class EditWaitUCViewModel:IDialogHostAware
    {
        private readonly IEventAggregator aggregator;
        private IDialogParameters _parameters;

        public EditWaitUCViewModel(IEventAggregator _aggregator)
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
                WaitInfoDTO = _parameters.GetValue<WaitInfoDTO>("OldWaitInfo");
                DialogHost.Close("RootDialog", new DialogResult(ButtonResult.No));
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
                paras.Add("NewWaitItem", WaitInfoDTO);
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
            _parameters = parameters;
            //此处进行副本复制,解决点击取消后,弹窗修改污染源数据
            var old = parameters.GetValue<WaitInfoDTO>("OldWaitInfo");
            WaitInfoDTO = new WaitInfoDTO
            {
                WaitId = old.WaitId,
                Title = old.Title,
                Content = old.Content,
                Status = old.Status
            };
        }

        public WaitInfoDTO WaitInfoDTO { get; set; } = new WaitInfoDTO();
    }
}
