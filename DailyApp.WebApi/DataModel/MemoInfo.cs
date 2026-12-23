namespace DailyApp.WebApi.DataModel
{
    public class MemoInfo
    {
        public int MemoId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }
}
