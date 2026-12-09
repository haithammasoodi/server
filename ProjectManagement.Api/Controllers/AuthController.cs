using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Abstraction.ApplicationService;
using ProjectManagement.Application.DTOs.AuthDTO;

namespace ProjectManagement.Api.Controllers
{
    [Route( "api/[controller]" )]
    [ApiController]
    public class AuthController( IAuthService authService ) : ControllerBase
    {
        [HttpPost( "register" )]
        public async Task<IActionResult> Register( RegisterDTO model )
        {
            var result = await authService.Register( model );
            if ( string.IsNullOrEmpty( result ) )
            {
                return BadRequest( "There is some issue, please try again later!" );
            }
            return Ok( result );
        }

        [HttpPost( "login" )]
        public async Task<IActionResult> Login( LoginDTO model )
        {
            var result = await authService.Login( model );
            if ( string.IsNullOrEmpty( result ) )
            {
                return BadRequest( "There is some issue, please try again later!" );
            }
            return Ok( result );
        }
    }
}
