using Microsoft.AspNetCore.Authorization;

namespace KooliProjekt.WebAPI.Controllers
{
    // Only users with the "Admin" role claim (User.IsAdmin = true) can use these controllers
    [Authorize(Roles = "Admin")]
    public abstract class AdminApiBaseController : ApiControllerBase
    {
    }
}
