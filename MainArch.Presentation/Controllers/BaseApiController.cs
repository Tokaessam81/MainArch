using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MainArch.Presentation.Errors;
using MainArch.Application.Common;

namespace MainArch.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult HandleResult(ServiceResult<bool> result)
        {
            if (result == null)
                return StatusCode(500, new ApiResponse(500, "Unexpected null result"));

            if (!result.Success)
                return StatusCode(result.StatusCode, new ApiResponse(result.StatusCode, result.Message));

            var code = result.StatusCode <= 0 ? 200 : result.StatusCode;
            return StatusCode(code, new ApiResponse(200, result.Message));
        }

        protected IActionResult HandleResult<T>(ServiceResult<T> result)
        {
            if (result == null)
                return StatusCode(500, new ApiResponse<T>(500, "Unexpected null result", default!));

            if (!result.Success)
                return StatusCode(result.StatusCode, new ApiResponse<T>(result.StatusCode, result.Message, default!));

            var code = result.StatusCode <= 0 ? 200 : result.StatusCode;
            return StatusCode(code, new ApiResponse<T>(code, result.Message, result.Data));
        }
        protected IActionResult HandlePagedResult<T>(ServiceResult<Pagination<T>> result)
        {
            if (result == null)
                return StatusCode(500, new ApiResponse(500, "Unexpected null result"));

            if (!result.Success)
                return StatusCode(result.StatusCode, new ApiResponse(result.StatusCode, result.Message));

            var code = result.StatusCode <= 0 ? 200 : result.StatusCode;
            return StatusCode(code, new PagedApiResponse<T>(code, result.Message, result.Data));
        }

    }
}
