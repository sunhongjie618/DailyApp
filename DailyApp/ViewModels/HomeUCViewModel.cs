using DailyApp.DTO;
using DailyApp.HttpClients;
using DailyApp.Models;
using DailyApp.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DailyApp.ViewModels
{
    public class HomeUCViewModel:BindableBase,INavigationAware
    {
        private readonly string _userEmail;
        private readonly HttpRestClient _httpRestClient;
		//自定义对话服务
		private readonly DialogHostService _dialogHostService;

		private readonly IRegionManager _regionManager;
        private readonly IEventAggregator _eventAggregator;



        public HomeUCViewModel(HttpRestClient httpRestClient,DialogHostService dialogHostService, IRegionManager regionManager, IEventAggregator eventAggregator)
        {
            //构造函数获取当前登录账号的邮箱信息
            var mainVM = App.Current.MainWindow.DataContext as MainWinViewModel;
            _userEmail = mainVM?.UserEmail;

            _httpRestClient = httpRestClient;
			_regionManager = regionManager;
			_eventAggregator = eventAggregator;

            CreateStatPanelList();
			GetWaitList();
			CallStatMemo();
            GetMemoList();

            _eventAggregator.GetEvent<MessageEvent4>().Subscribe(GetMemoList);
            _eventAggregator.GetEvent<MessageEvent5>().Subscribe(GetWaitList);


            
            _dialogHostService =dialogHostService;
			OpenAddWaitDialogCmm = new DelegateCommand(OpenAddWaitDialog);
			OpenAddMemoDialogCmm = new DelegateCommand(OpenAddMemoDialog);
            ChangeWaitStatusCmm = new DelegateCommand<WaitInfoDTO>(ChangeWaitStatus);
			ShowEditWaitDialogCmm = new DelegateCommand<WaitInfoDTO>(ShowEditWaitDialog);
            ShowEditMemoDialogCmm = new DelegateCommand<MemoInfoDTO>(ShowEditMemoDialog);
            NavigateCmm = new DelegateCommand<StatPanelInfo>(Navigate);
        }

		//统计面板数据
		private List<StatPanelInfo> _StatPanelList;

		public List<StatPanelInfo> StatPanelList
        {
			get { return _StatPanelList; }
			set { _StatPanelList = value;
				RaisePropertyChanged();
			}
		}

		//代办事项数据
		private List<WaitInfoDTO> _WaitList;

		public List<WaitInfoDTO> WaitList
        {
			get { return _WaitList; }
			set { _WaitList = value;
				RaisePropertyChanged();
			}
		}


        //备忘录数据
        private List<MemoInfoDTO> _MenoList;

        public List<MemoInfoDTO> MenoList
        {
            get { return _MenoList; }
            set { _MenoList = value;
				RaisePropertyChanged();
			}
        }





        //初始数据
        private void CreateStatPanelList()
		{
			StatPanelList = new List<StatPanelInfo>();

			StatPanelList.Add(new StatPanelInfo() { Icon = "ClockFast", ItemName = "汇总", BackColor = "#FF0CA0FF", ViewName = "WaitUC",Result="0" });
			StatPanelList.Add(new StatPanelInfo() { Icon = "ClockCheckOutline", ItemName = "已完成", BackColor = "#FF1ECA3A", ViewName = "WaitUC",Result="0" });
			StatPanelList.Add(new StatPanelInfo() { Icon = "ChartLineVariant", ItemName = "完成比例", BackColor = "#FF02C6DC", ViewName = "WaitUC" , Result = "0%" });
			StatPanelList.Add(new StatPanelInfo() { Icon = "PlaylistStar", ItemName = "备忘录", BackColor = "#FFFFA000", ViewName = "MemoUC",Result="20" });
        }

		private void GetWaitList()
		{
			WaitList = new List<WaitInfoDTO>();

			ApiRequest apiRequest = new ApiRequest();
			apiRequest.Method = RestSharp.Method.GET;
			apiRequest.Route = $"WaitInfo/incompletedwait?userEmail={_userEmail}";

			ApiResponse<List<WaitInfoDTO>> response = _httpRestClient.Execute<List<WaitInfoDTO>>(apiRequest);

			if (response.Code == 200)
			{
				if (response.Data != null)
				{
                    WaitList = response.Data;
					CallStatWait();
                }
				
			}
			else
			{
				WaitList = new List<WaitInfoDTO>();
			}

        }


		#region 接收待办事项统计数据

		private StatWaitDTO statWaitDTO { get; set; } = new StatWaitDTO();

		private void CallStatWait()
		{
            ApiRequest apiRequest = new ApiRequest();
            apiRequest.Method = RestSharp.Method.GET;
            apiRequest.Route = $"WaitInfo/statwait?userEmail={_userEmail}";
			ApiResponse<StatWaitDTO> apiResponse = _httpRestClient.Execute<StatWaitDTO>(apiRequest);

			if (apiResponse.Code == 200)
			{
				if (apiResponse.Data != null)
				{
                    statWaitDTO = apiResponse.Data;

					RefreshWaitStat();
                }
			}
        }
		//更新待办数据统计
		private void RefreshWaitStat()
		{
			StatPanelList[0].Result = statWaitDTO.TotalCount.ToString();
			StatPanelList[1].Result = statWaitDTO.FinishCount.ToString();
			StatPanelList[2].Result = statWaitDTO.FinishPercent;
        }


        #endregion

        #region 添加待办事项弹窗命令

		public DelegateCommand OpenAddWaitDialogCmm { get; set; }
		private async void OpenAddWaitDialog()
		{

			var result= await _dialogHostService.ShowDialog("AddWaitUC",null);

			if (result.Result == ButtonResult.OK)
			{
				//接收数据
				if (result.Parameters.ContainsKey("AddWaitItem"))
				{
                    var addModel = result.Parameters.GetValue<WaitInfoDTO>("AddWaitItem");
                    addModel.UserEmail = _userEmail;
					//调用api
					//测试
					ApiRequest apiRequest = new ApiRequest();
					apiRequest.Method = RestSharp.Method.POST;
					apiRequest.Parameters = addModel;
					apiRequest.Route = "WaitInfo/addwaititem";
					ApiResponse<AddWaitInfoResponse> apiResponse = _httpRestClient.Execute<AddWaitInfoResponse>(apiRequest);
					if (apiResponse.Code == 200)
					{
						//MessageBox.Show("添加成功"); 测试
						CallStatWait();
						GetWaitList();
						
                    }
                }

				
			}
			
        }

        #endregion





        //接收导航并处理
        public void OnNavigatedTo(NavigationContext navigationContext)
        {
			if (navigationContext.Parameters.ContainsKey("LoginName"))
			{
				string loginName = navigationContext.Parameters.GetValue<string>("LoginName");
				DateTime now = DateTime.Now;
				string[] week = new string[7] { "星期日", "星期一" ,"星期二", "星期三" ,"星期四" ,"星期五", "星期六" };
				WelcomeContext = $"欢迎用户:{loginName},现在是{now.ToString("yyy-MM-dd")}{week[(int)now.DayOfWeek]}";
				CallStatWait();
            }
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
			return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            
        }

        private string _WelcomeContext;

		public string WelcomeContext
		{
			get { return _WelcomeContext; }
			set { _WelcomeContext = value;
				RaisePropertyChanged();
			}
		}

        #region 修改待办事项状态

		public DelegateCommand<WaitInfoDTO> ChangeWaitStatusCmm { get; set; }

		private void ChangeWaitStatus(WaitInfoDTO updateWait)
		{
			ApiRequest apiRequest= new ApiRequest();
			apiRequest.Method = RestSharp.Method.PUT;
			UpdateWaitStatusRequest update=new UpdateWaitStatusRequest { WaitId=updateWait.WaitId,Status=updateWait.Status };
			apiRequest.Parameters = update;
			apiRequest.Route = "WaitInfo/updatewaitstatus";
			ApiResponse<long> response = _httpRestClient.Execute<long>(apiRequest);
			if (response.Code == 200)
			{
				//刷新
				GetWaitList();
				
			}
		}
        #endregion

        #region 编辑待办事项

        public DelegateCommand<WaitInfoDTO> ShowEditWaitDialogCmm { get; set; }

        private async void ShowEditWaitDialog(WaitInfoDTO waitInfoDTO)
        {
			DialogParameters paras = new DialogParameters();
			paras.Add("OldWaitInfo", waitInfoDTO);

            var result = await _dialogHostService.ShowDialog("EditWaitUC", paras);


			if (result.Result == ButtonResult.OK)
			{
				//接收数据
				if (result.Parameters.ContainsKey("NewWaitItem"))
				{
                    var newModel = result.Parameters.GetValue<WaitInfoDTO>("NewWaitItem");
                    newModel.UserEmail = _userEmail;

                    ApiRequest apiRequest = new ApiRequest();
                    apiRequest.Method = RestSharp.Method.PUT;
                    apiRequest.Parameters = newModel;
                    apiRequest.Route = "WaitInfo/updatewaititem";
                    ApiResponse<long> response = _httpRestClient.Execute<long>(apiRequest);
                    if (response.Code == 200)
                    {
						//刷新
                        GetWaitList();
                        
                    }
                }
			}
           
        }

        #endregion

        #region 统计面板导航

		public DelegateCommand<StatPanelInfo> NavigateCmm { get; set; }

		private void Navigate(StatPanelInfo statPanelInfo)
		{
			if (!string.IsNullOrEmpty(statPanelInfo.ViewName))
			{
				if (statPanelInfo.ItemName == "已完成")
				{
					NavigationParameters paras = new NavigationParameters();
					paras.Add("SelectedIndex", 2);
                    //_eventAggregator.GetEvent<MessageEvent3>().Publish(1);
                    _regionManager.Regions["MainViewRegion"].RequestNavigate(statPanelInfo.ViewName,paras);
                }
				else if(statPanelInfo.ItemName== "汇总")
				{
					_eventAggregator.GetEvent<MessageEvent3>().Publish(1);
                    //_regionManager.Regions["MainViewRegion"].RequestNavigate(statPanelInfo.ViewName);
                }
				else if (statPanelInfo.ItemName == "备忘录")
				{
                    _eventAggregator.GetEvent<MessageEvent3>().Publish(2);
                    //_regionManager.Regions["MainViewRegion"].RequestNavigate(statPanelInfo.ViewName);
                }
                
            }
		}

        #endregion


        #region 备忘录代码块

		//统计备忘录记录数量
		private void CallStatMemo()
		{
            ApiRequest apiRequest = new ApiRequest();
            apiRequest.Method = RestSharp.Method.GET;
            apiRequest.Route = $"MemoInfo/statmemo?userEmail={_userEmail}";
            ApiResponse<int> apiResponse = _httpRestClient.Execute<int>(apiRequest);

            if (apiResponse.Code == 200)
            {

					StatPanelList[3].Result = apiResponse.Data.ToString();

                
            }
        }



        #endregion

        #region 添加备忘录弹窗命令

        public DelegateCommand OpenAddMemoDialogCmm { get; set; }
        private async void OpenAddMemoDialog()
        {

            var result = await _dialogHostService.ShowDialog("AddMemoUC", null);

            if (result.Result == ButtonResult.OK)
            {
                //接收数据
                if (result.Parameters.ContainsKey("AddMemoItem"))
                {
                    var addModel = result.Parameters.GetValue<MemoInfoDTO>("AddMemoItem");
                    addModel.UserEmail = _userEmail;
                    //调用api
                    //测试
                    ApiRequest apiRequest = new ApiRequest();
                    apiRequest.Method = RestSharp.Method.POST;
                    apiRequest.Parameters = addModel;
                    apiRequest.Route = "MemoInfo/addmemoitem";
                    ApiResponse<AddMemoInfoResponse> apiResponse = _httpRestClient.Execute<AddMemoInfoResponse>(apiRequest);
                    if (apiResponse.Code == 200)
                    {
                        //MessageBox.Show("添加成功"); 测试
                        CallStatMemo();
						GetMemoList();
                        

                    }
                }


            }

        }

        private void GetMemoList()
        {
            MenoList = new List<MemoInfoDTO>();

            ApiRequest apiRequest = new ApiRequest();
            apiRequest.Method = RestSharp.Method.GET;
            apiRequest.Route = $"MemoInfo/querymemolist?userEmail={_userEmail}";

            ApiResponse<List<MemoInfoDTO>> response = _httpRestClient.Execute<List<MemoInfoDTO>>(apiRequest);

            if (response.Code == 200)
            {
                if (response.Data != null)
                {
                    MenoList = response.Data;
                    CallStatMemo();
                }

            }
            else
            {
                MenoList = new List<MemoInfoDTO>();
            }

        }




        #endregion

        #region 编辑备忘录

		public DelegateCommand<MemoInfoDTO> ShowEditMemoDialogCmm { get; set; }

		private async void ShowEditMemoDialog(MemoInfoDTO memoInfoDTO)
		{
            DialogParameters paras = new DialogParameters();
            paras.Add("OldMemoInfo", memoInfoDTO);

            var result = await _dialogHostService.ShowDialog("EditMemoUC", paras);


            if (result.Result == ButtonResult.OK)
            {
                //接收数据
                if (result.Parameters.ContainsKey("NewMemoItem"))
                {
                    var newModel = result.Parameters.GetValue<MemoInfoDTO>("NewMemoItem");


                    ApiRequest apiRequest = new ApiRequest();
                    apiRequest.Method = RestSharp.Method.PUT;
                    apiRequest.Parameters = newModel;
                    apiRequest.Route = "MemoInfo/updatememoitem";
                    ApiResponse<long> response = _httpRestClient.Execute<long>(apiRequest);
                    if (response.Code == 200)
                    {
                        //刷新
                        GetMemoList();
                        
                    }
                }
            }
        }


        #endregion



    }
}
