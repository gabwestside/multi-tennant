using MarketMultiTenant.Application.DTOs.Common;
using Microsoft.AspNetCore.Mvc;

namespace MarketMultiTenant.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult HandleResult<T>(Result<T> result)
        {
            if (result.Success && result.Data != null)
                return Ok(result.Data);

            if (result.Success)
                return NoContent();

            if (result.ErrorMessage != null)
                return BadRequest(new { error = result.ErrorMessage });

            if (result.Errors != null)
                return BadRequest(new { errors = result.Errors });

            return BadRequest();
        }

        protected IActionResult HandleResult(Result result)
        {
            if (result.Success)
                return NoContent();

            if (result.ErrorMessage != null)
                return BadRequest(new { error = result.ErrorMessage });

            if (result.Errors != null)
                return BadRequest(new { errors = result.Errors });

            return BadRequest();
        }
    }
}
