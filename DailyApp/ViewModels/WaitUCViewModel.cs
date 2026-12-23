using DailyApp.DTO;
using DailyApp.HttpClients;
using DailyApp.Models;
using DailyApp.ViewModels.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DailyApp.ViewModels
{
    //代办事项视图模型
    public class WaitUCViewModel:BindableBase,INavigationAware
    {
        private readonly HttpRestClient _httpRestClient;
        private readonly IEventAggregator _eventAggregator;
        private readonly string _userEmail;

        private List<WaitInfoDTO> _WaitList;

        public List<WaitInfoDTO> WaitList
        {
            get { return _WaitList; }
            set
            {
                _WaitList = value;
                RaisePropertyChanged();
            }
        }

        public WaitUCViewModel(HttpRestClient httpRestClient, IEventAggregator eventAggregator)
        {
            var mainVM = App.Current.MainWindow.DataContext as MainWinViewModel;
            _userEmail = mainVM?.UserEmail;


            ShowAddWaitCmm = new DelegateCommand(ShowAddWait);
            QueryWaitListCmm = new DelegateCommand(QueryWaitList);
            AddWaitCmm = new DelegateCommand(AddWait);
            DelWaitCmm = new DelegateCommand<WaitInfoDTO>(DelWait);
            _httpRestClient = httpRestClient;
            _eventAggregator = eventAggregator;
        }

        //显示添加待办
        private bool _IsShowAddWait;

        public bool IsShowAddWait
        {
            get { return _IsShowAddWait; }
            set { _IsShowAddWait = value;
                RaisePropertyChanged();
            }
        }

        private void ShowAddWait()
        {
            

            IsShowAddWait = true;
        }

        public DelegateCommand ShowAddWaitCmm { get; set; }



        public string SearchWaitTitle { get; set; }


        private int _SearchWaitIndex;

        public int SearchWaitIndex
        {
            get { return _SearchWaitIndex; }
            set { _SearchWaitIndex = value;
                RaisePropertyChanged();
            }
        }

        private int _AddSelectedIndex=0;

        public int AddSelectedIndex
        {
            get { return _AddSelectedIndex; }
            set { _AddSelectedIndex = value; }
        }



        public DelegateCommand QueryWaitListCmm { get; set; }



        #region 查询待办事项列表
        private void QueryWaitList()
        {
            WaitList = new List<WaitInfoDTO>();

            int? status = null;
            if (SearchWaitIndex == 1)
            {
                status = 0;
            }
            if (SearchWaitIndex == 2)
            {
                status = 1;
            }

            ApiRequest apiRequest = new ApiRequest();
            apiRequest.Method = RestSharp.Method.GET;
            apiRequest.Route = $"WaitInfo/querywaitlist?keyword={SearchWaitTitle}&status={status}&userEmail={_userEmail}";

            ApiResponse<List<WaitInfoDTO>> response = _httpRestClient.Execute<List<WaitInfoDTO>>(apiRequest);

            if (response.Code == 200)
            {
                if (response.Data != null)
                {
                    WaitList = response.Data;

                    visibility = (WaitList.Count > 0) ? Visibility.Hidden : Visibility.Visible;

                }

            }
            else
            {
                WaitList = new List<WaitInfoDTO>();
            }
        }

        #endregion

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            if (navigationContext.Parameters.ContainsKey("SelectedIndex"))
            {
                SearchWaitIndex = navigationContext.Parameters.GetValue<int>("SelectedIndex");
            }
            else
            {
                SearchWaitIndex = 0;
            }
            QueryWaitList();
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            
        }


        #region 查询结果为空时显示图片

        private Visibility _visibility;

        public Visibility visibility
        {
            get { return _visibility; }
            set
            {
                _visibility = value;
                RaisePropertyChanged();
            }
        }

        #endregion


        #region 区域内添加待办事项

        private WaitInfoDTO _waitInfoDTO=new WaitInfoDTO();

        public WaitInfoDTO waitInfoDTO
        {
            get { return _waitInfoDTO; }
            set
            {
                _waitInfoDTO = value;
                RaisePropertyChanged();
            }
        }

        public DelegateCommand AddWaitCmm { get; set; }

        private void AddWait()
        {
            ApiRequest apiRequest = new ApiRequest();
            apiRequest.Method = RestSharp.Method.POST;
            waitInfoDTO.UserEmail = _userEmail;
            waitInfoDTO.Status = AddSelectedIndex;
            apiRequest.Parameters = waitInfoDTO;
            apiRequest.Route = "WaitInfo/addwaititem";
            ApiResponse<AddWaitInfoResponse> apiResponse = _httpRestClient.Execute<AddWaitInfoResponse>(apiRequest);

            if (apiResponse.Code == 200)
            {
                QueryWaitList();

                _eventAggregator.GetEvent<MessageEvent5>().Publish();
                waitInfoDTO = new WaitInfoDTO();
                IsShowAddWait = false;

            }

        }
        #endregion

        #region 删除待办事项

        public DelegateCommand<WaitInfoDTO> DelWaitCmm { get; set; }

        private void DelWait(WaitInfoDTO waitInfoDTO)
        {
            var delResult = MessageBox.Show("确定删除吗?", "温馨提示", MessageBoxButton.OKCancel);

            if (delResult == MessageBoxResult.OK)
            {
                ApiRequest apiRequest = new ApiRequest();
                apiRequest.Method = RestSharp.Method.DELETE;
                waitInfoDTO.UserEmail = _userEmail;
                apiRequest.Route = $"WaitInfo/deletewait?waitId={waitInfoDTO.WaitId}&userEmail={waitInfoDTO.UserEmail}";
                ApiResponse<long> apiResponse = _httpRestClient.Execute<long>(apiRequest);

                if (apiResponse.Code == 200)
                {
                    QueryWaitList();

                    _eventAggregator.GetEvent<MessageEvent5>().Publish();
                }
            }
        }



        #endregion

    }
}
