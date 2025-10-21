

using Microsoft.AspNetCore.Mvc;
using RandomUserApp.Business.Interfaces;
using RandomUserApp.Domain;

namespace RandomUserApp.Api.Controllers
{
    [ApiController] 
    [Route("api/[controller]")] 
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

       
        [HttpGet("random")]
        public ActionResult<User> GetRandomUser()
        {
            
            var user = _userService.GetRandomUser();

            
            return Ok(user);
        }
    }
}