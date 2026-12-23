namespace DailyApp.WebApi.DTO
{
    public class AddMemoInfoResponse
    {
        public int MemoId { get; set; }
        public string Result { get; set; }
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }
}
