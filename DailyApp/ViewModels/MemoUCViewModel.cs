using DailyApp.DTO;
using DailyApp.HttpClients;
using DailyApp.Models;
using DryIoc.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DailyApp.ViewModels
{
    public class MemoUCViewModel:BindableBase,INavigationAware
    {
        private readonly HttpRestClient _httpRestClient;
        private readonly IEventAggregator _eventAggregator;
        private readonly string _userEmail;

        private List<MemoInfoDTO> _MemoList;

        public List<MemoInfoDTO> MemoList
        {
            get { return _MemoList; }
            set
            {
                _MemoList = value;
                RaisePropertyChanged();
            }
        }

        public MemoUCViewModel(HttpRestClient httpRestClient, IEventAggregator eventAggregator)
        {
            var mainVM = App.Current.MainWindow.DataContext as MainWinViewModel;
            _userEmail = mainVM?.UserEmail;


            QueryMemoListCmm = new DelegateCommand(QueryMemoList);
            ShowAddMemoCmm = new DelegateCommand(ShowAddMemo);
            AddMemoCmm = new DelegateCommand(AddMemo);
            DelMemoCmm = new DelegateCommand<MemoInfoDTO>(DelMemo);
            _httpRestClient = httpRestClient;
            _eventAggregator = eventAggregator;
        }

        //显示添加备忘录
        private bool _IsShowAddMemo;

        public bool IsShowAddMemo
        {
            get { return _IsShowAddMemo; }
            set
            {
                _IsShowAddMemo = value;
                RaisePropertyChanged();
            }
        }

        private void ShowAddMemo()
        {
            IsShowAddMemo = true;
        }

        public DelegateCommand ShowAddMemoCmm { get; set; }

        public string SearchMemoTitle { get; set; }

        public DelegateCommand QueryMemoListCmm { get; set; }



        #region 查询备忘录列表
        private void QueryMemoList()
        {
            MemoList = new List<MemoInfoDTO>();

            ApiRequest apiRequest = new ApiRequest();
            apiRequest.Method = RestSharp.Method.GET;
            apiRequest.Route = $"MemoInfo/querymemolist?keyword={SearchMemoTitle}&userEmail={_userEmail}";

            ApiResponse<List<MemoInfoDTO>> response = _httpRestClient.Execute<List<MemoInfoDTO>>(apiRequest);

            if (response.Code == 200)
            {
                if (response.Data != null)
                {
                    MemoList = response.Data;

                    visibility = (MemoList.Count > 0) ? Visibility.Hidden : Visibility.Visible;
                }

            }
            else
            {
                MemoList = new List<MemoInfoDTO>();
            }

        }

        #endregion


        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            QueryMemoList();
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            
        }

        #region 是否显示列表

        private Visibility _visibility;

        public Visibility visibility
        {
            get { return _visibility; }
            set { _visibility = value;
                RaisePropertyChanged();
            }
        }


        #endregion

        #region 区域内添加备忘录


        private MemoInfoDTO _memoInfoDTO=new MemoInfoDTO();

        public MemoInfoDTO memoInfoDTO
        {
            get { return _memoInfoDTO; }
            set { _memoInfoDTO = value;
                RaisePropertyChanged();
            }
        }


        public DelegateCommand AddMemoCmm { get; set; }

        private void AddMemo()
        {
            ApiRequest apiRequest = new ApiRequest();
            apiRequest.Method = RestSharp.Method.POST;
            memoInfoDTO.UserEmail = _userEmail;
            apiRequest.Parameters = memoInfoDTO;
            apiRequest.Route = "MemoInfo/addmemoitem";
            ApiResponse<AddMemoInfoResponse> apiResponse = _httpRestClient.Execute<AddMemoInfoResponse>(apiRequest);

            if (apiResponse.Code == 200)
            {
                QueryMemoList();

                _eventAggregator.GetEvent<MessageEvent4>().Publish();
                memoInfoDTO = new MemoInfoDTO();
                IsShowAddMemo = false;//隐藏对话主机服务
            }

        }

        #endregion



        #region 删除备忘录

        public DelegateCommand<MemoInfoDTO> DelMemoCmm { get; set; }

        private void DelMemo(MemoInfoDTO memoInfoDTO)
        {
            var selResult = MessageBox.Show("确定删除吗?","温馨提示",MessageBoxButton.OKCancel);

            if (selResult == MessageBoxResult.OK)
            {
                ApiRequest apiRequest = new ApiRequest();
                apiRequest.Method = RestSharp.Method.DELETE;
                memoInfoDTO.UserEmail = _userEmail;
                apiRequest.Route = $"MemoInfo/deletememo?memoId={memoInfoDTO.MemoId}&userEmail={memoInfoDTO.UserEmail}";
                ApiResponse<long> apiResponse = _httpRestClient.Execute<long>(apiRequest);

                if (apiResponse.Code == 200)
                {
                    QueryMemoList();

                    _eventAggregator.GetEvent<MessageEvent4>().Publish();
                }
            }
        }

        #endregion


    }
}
