namespace DailyApp.WebApi.DTO
{
    public class MemoInfoDTO
    {
        public int MemoId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string UserEmail { get; set; } = string.Empty;
    }
}
