namespace DailyApp.WebApi.DTO
{
    public class WaitInfoDTO
    {
        //待办事项DTO(添加待办事项DTO)
        public int WaitId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        //0-待办 1-已完成
        public int Status { get; set; }
        public string UserEmail { get; set; }
    }
}
