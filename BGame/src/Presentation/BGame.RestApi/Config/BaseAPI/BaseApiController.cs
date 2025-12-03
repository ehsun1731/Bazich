using BGame.RestApi.Config.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Config.BaseAPI;

[Authorize]
[ApiController]
[ApiVersion(ApiVersionConstants.Current)] 
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class BaseApiController : ControllerBase
{
}


