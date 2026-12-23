namespace DailyApp.WebApi.DataModel
{
    //待办事项数据模型
    public class WaitInfo
    {
        public int WaitId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int Status { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }
}
