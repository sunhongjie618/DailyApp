using DailyApp.WebApi.DataModel;
using DailyApp.WebApi.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DailyApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemoInfoController : ControllerBase
    {
        private readonly MyDbContext _db;
        private readonly ILogger<WaitInfoController> _logger;

        public MemoInfoController(MyDbContext db, ILogger<WaitInfoController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet("statmemo")]
        public async Task<ActionResult<ApiResponse<int>>> StatMemo([FromQuery] string userEmail)
        {
            try
            {
                var list = await _db.MemoInfos.Where(m=>m.UserEmail==userEmail).ToListAsync();//所有记录
                int count = list.Count;
                return Ok(ApiResponse<int>.Success(count, "获取待办事项记录成功"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<int>.Fail("获取待办事项记录失败!"));
            }
        }


        [HttpGet("querymemolist")]
        public async Task<ActionResult<ApiResponse<List<MemoInfoDTO>>>> QueryMemoList([FromQuery] string? keyword, [FromQuery] string userEmail)
        {
            try
            {
                var query = _db.MemoInfos.Where(m=>m.UserEmail==userEmail).AsNoTracking().AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    query = query.Where(m => m.Title.Contains(keyword));
                }

                var list = await query.Select(m => new MemoInfoDTO
                {
                    MemoId=m.MemoId,
                    Title=m.Title,
                    Content=m.Content,
                    UserEmail=m.UserEmail
                }).ToListAsync();

                return Ok(ApiResponse<List<MemoInfoDTO>>.Success(list, "查询成功!"));

            }
            catch(Exception ex)
            {
                return BadRequest(ApiResponse<List<MemoInfoDTO>>.Fail(ex.Message));
            }
        }

        [HttpPost("addmemoitem")]
        public async Task<ActionResult<ApiResponse<AddMemoInfoResponse>>> AddMemoItem([FromBody] MemoInfoDTO memoInfoDTO)
        {
            string Title = memoInfoDTO.Title;
            string Content = memoInfoDTO.Content;
            string UserEmail = memoInfoDTO.UserEmail;

            try
            {
                if (string.IsNullOrEmpty(Title) || string.IsNullOrEmpty(Content))
                {
                    return BadRequest(ApiResponse<AddMemoInfoResponse>.Fail("所建备忘录标题和内容不能为空"));
                }

                var memoinfo = new MemoInfo { Title = Title, Content = Content,UserEmail=UserEmail,CreateTime=DateTime.Now  };
                _db.MemoInfos.Add(memoinfo);
                await _db.SaveChangesAsync();
                _logger.LogInformation($"备忘录{memoinfo.MemoId}创建成功!");

                var response = new AddMemoInfoResponse
                {
                    CreateTime = DateTime.Now,
                    Result = "创建成功",
                    MemoId=memoInfoDTO.MemoId
                };

                return Ok(ApiResponse<AddMemoInfoResponse>.Success(response, "备忘录创建成功!"));


            }
            catch
            {
                return BadRequest(ApiResponse<AddWaitInfoResponse>.Fail("备忘录创建失败!"));
            }
        }


        [HttpPut("updatememoitem")]
        public async Task<ActionResult<ApiResponse<long>>> UpdateMemoItem([FromBody] MemoInfoDTO request)
        {
            try
            {
                var memoInfo = await _db.MemoInfos.FindAsync(request.MemoId);
                if (memoInfo != null)
                {
                    memoInfo.UserEmail = request.UserEmail;
                    memoInfo.Title = request.Title;
                    memoInfo.Content = request.Content;
                    var res = await _db.SaveChangesAsync();
                    if (res == 1)
                    {
                        return Ok(ApiResponse<long>.Success(memoInfo.MemoId, "更新成功"));
                    }
                    else
                    {
                        return BadRequest(ApiResponse<long>.Fail("备忘录状态更新失败!"));
                    }
                }
                else
                {
                    return BadRequest(ApiResponse<long>.Fail("请确认备忘录ID是否正确!"));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<long>.Fail(ex.Message));
            }
        }

        //此处可以优化，在表中添加软删除字段
        [HttpDelete("deletememo")]
        public async Task<ActionResult<ApiResponse<long>>> DelMemo(int memoId,string userEmail)
        {
            try
            {
                var memoInfo = await _db.MemoInfos.FindAsync(memoId);

                if (memoInfo!.UserEmail != userEmail)
                {
                    return BadRequest(ApiResponse<long>.Fail("无权限!"));
                }

                if (memoInfo == null)
                {
                    return BadRequest(ApiResponse<long>.Fail("待删除备忘录Id不存在"));
                }

                _db.MemoInfos.Remove(memoInfo);

                int result = await _db.SaveChangesAsync();
                if (result == 1)
                {
                    return Ok(ApiResponse<long>.Success(memoId, $"{memoId}删除成功!"));
                }
                else
                {
                    return BadRequest(ApiResponse<long>.Fail("删除失败!"));
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<long>.Fail(ex.Message));
            }
        }



    }
}
