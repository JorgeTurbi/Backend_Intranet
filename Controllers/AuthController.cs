using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using BackendIntranet.Services;
using DTOS;
using Helper;
using Microsoft.AspNetCore.Mvc;

namespace BackendIntranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUser _user;

        public AuthController(IUser user)
        {
            _user = user;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto user)
        {
            return Ok(await _user.Registro(user));
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto user)
        {
            var ip = HttpContext.GetClientIp();
            var userAgent = HttpContext.GetUserAgent();
            return Ok(await _user.Login(user,ip,userAgent));
        }
    }
}