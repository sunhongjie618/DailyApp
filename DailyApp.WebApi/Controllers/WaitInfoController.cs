using DailyApp.WebApi.DataModel;
using DailyApp.WebApi.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DailyApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WaitInfoController : ControllerBase
    {
        private readonly MyDbContext _db;
        private readonly ILogger<WaitInfoController> _logger;
        public WaitInfoController(MyDbContext db, ILogger<WaitInfoController> logger)
        {
            _db = db;
            _logger = logger;
        }
        [HttpGet("statwait")]
        public async Task<ActionResult<ApiResponse<StatWaitIDTO>>> StatWait([FromQuery] string userEmail)
        {
            try
            {
                var list = await _db.WaitInfos.Where(w=>w.UserEmail==userEmail).ToListAsync();//所有记录
                var finishList = list.Where(t => t.Status == 1).ToList();
                StatWaitIDTO stat = new StatWaitIDTO { TotalCount = list.Count, FinishCount = finishList.Count };
                return Ok(ApiResponse<StatWaitIDTO>.Success(stat,"获取待办事项记录成功"));
            }
            catch (Exception ex) {
                return BadRequest(ApiResponse<StatWaitIDTO>.Fail("获取待办事项记录失败!"));
            }
        }

        [HttpPost("addwaititem")]
        public async Task<ActionResult<ApiResponse<AddWaitInfoResponse>>> AddWaitItem([FromBody]WaitInfoDTO waitInfoDTO)
        {
            string Title = waitInfoDTO.Title;
            string Content = waitInfoDTO.Content;
            int Status = waitInfoDTO.Status;
            string UserEmail = waitInfoDTO.UserEmail;

            try
            {
                if (string.IsNullOrEmpty(Title) || string.IsNullOrEmpty(Content))
                {
                    return BadRequest(ApiResponse<AddWaitInfoResponse>.Fail("所建待办事项标题和内容不能为空"));
                }

                var waitInfo = new WaitInfo { Title = Title, Content = Content, Status = Status,UserEmail=UserEmail };
                _db.WaitInfos.Add(waitInfo);
                await _db.SaveChangesAsync();
                _logger.LogInformation($"待办事项{waitInfo.WaitId}创建成功!");

                var response = new AddWaitInfoResponse
                {
                    CreateTime = DateTime.Now,
                    Result = "创建成功",
                    WaitId = waitInfo.WaitId
                };

                return Ok(ApiResponse<AddWaitInfoResponse>.Success(response, "待办事项创建成功!"));


            }
            catch
            {
                return BadRequest(ApiResponse<AddWaitInfoResponse>.Fail("待办事项创建失败!")); 
            }
        }

        //之后要给每个待办事项加个拥有者

        [HttpGet("incompletedwait")]
        public async Task<ActionResult<ApiResponse<List<WaitInfoDTO>>>> GetInCompletedStatWait([FromQuery] string userEmail)
        {
            try
            {
                var awaitlist = await _db.WaitInfos.Where(w => w.Status == 0&&w.UserEmail==userEmail).Select(w=>new WaitInfoDTO { WaitId=w.WaitId,Content=w.Content,Title=w.Title}).AsNoTracking().ToListAsync();
                return Ok(ApiResponse<List<WaitInfoDTO>>.Success(awaitlist));
            }
            catch(Exception ex) 
            {
                return BadRequest(ApiResponse<List<WaitInfoDTO>>.Fail(ex.Message));
            }
        }


        [HttpPut("updatewaitstatus")]
        public async Task<ActionResult<ApiResponse<long>>> UpdateStatus([FromBody] UpdateWaitStatusRequest request)
        {
            try
            {
                var waitInfo = await _db.WaitInfos.FindAsync(request.WaitId);
                if (waitInfo != null)
                {
                    waitInfo.Status = request.Status;
                    var res= await _db.SaveChangesAsync();
                    if (res == 1)
                    {
                        return Ok(ApiResponse<long>.Success(waitInfo.WaitId, "更新成功"));
                    }
                    else
                    {
                        return BadRequest(ApiResponse<long>.Fail("待办项状态更新失败!"));
                    }     
                }
                else
                {
                    return BadRequest(ApiResponse<long>.Fail("请确认待办事项ID是否正确!"));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<long>.Fail(ex.Message));
            }
        }

        [HttpPut("updatewaititem")]
        public async Task<ActionResult<ApiResponse<long>>> UpdateWaitItem([FromBody] WaitInfoDTO request)
        {
            try
            {
                var waitInfo = await _db.WaitInfos.FindAsync(request.WaitId);
                if (waitInfo != null)
                {
                    waitInfo.Status=request.Status;
                    waitInfo.Title= request.Title;
                    waitInfo.Content = request.Content;
                    var res = await _db.SaveChangesAsync();
                    if (res == 1)
                    {
                        return Ok(ApiResponse<long>.Success(waitInfo.WaitId, "更新成功"));
                    }
                    else
                    {
                        return BadRequest(ApiResponse<long>.Fail("待办项更新失败!"));
                    }
                }
                else
                {
                    return BadRequest(ApiResponse<long>.Fail("请确认待办事项ID是否正确!"));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<long>.Fail(ex.Message));
            }
        }

        [HttpGet("querywaitlist")]
        public async Task<ActionResult<ApiResponse<List<WaitInfoDTO>>>> QueryWaitList([FromQuery] string? keyword,[FromQuery]int? status, [FromQuery] string userEmail)
        {
            try
            {
                var query = _db.WaitInfos.Where(w=>w.UserEmail==userEmail).AsNoTracking().AsQueryable();
                
                if (status != null)
                {
                        query = query.Where(w => w.Status == status);       
                }
                if (keyword != null)
                {
                    query = query.Where(w => w.Title.Contains(keyword));
                }

                var list = await query.Select(w => new WaitInfoDTO
                {
                    WaitId= w.WaitId,
                    Status=w.Status,
                    Content=w.Content,
                    Title=w.Title
                }).ToListAsync();


                return Ok(ApiResponse<List<WaitInfoDTO>>.Success(list,"查询成功!"));
                
            }
            catch (Exception ex) 
            {
                return BadRequest(ApiResponse<List<WaitInfoDTO>>.Fail(ex.Message));
            }

        }

        //此处可以优化，在表中添加软删除字段
        [HttpDelete("deletewait")]
        public async Task<ActionResult<ApiResponse<long>>> DelWait(int waitId, string userEmail)
        {
            try
            {
                var waitInfo = await _db.WaitInfos.FindAsync(waitId);

                if (waitInfo!.UserEmail != userEmail)
                {
                    return BadRequest(ApiResponse<long>.Fail("无权限!"));
                }

                if (waitInfo == null)
                {
                    return BadRequest(ApiResponse<long>.Fail("待删除待办事项Id不存在"));
                }

                _db.WaitInfos.Remove(waitInfo);

                int result = await _db.SaveChangesAsync();
                if (result == 1)
                {
                    return Ok(ApiResponse<long>.Success(waitId, $"{waitId}删除成功!"));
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
