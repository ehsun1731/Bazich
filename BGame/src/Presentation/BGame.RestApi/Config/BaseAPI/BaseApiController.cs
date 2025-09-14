using BGame.RestApi.Config.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Config.BaseAPI;

[ApiController]
[ApiVersion(ApiVersionConstants.Current)] 
[Route("api/v{version:apiVersion}/[controller]s")]
public abstract class BaseApiController : ControllerBase
{
}


