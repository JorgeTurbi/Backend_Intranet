using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BackendIntranet.Services;
using Microsoft.AspNetCore.Mvc;

namespace BackendIntranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartamentoController : ControllerBase
    {
        private readonly IUser _user;

        public DepartamentoController(IUser user)
        {
            _user = user;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _user.GetAllDepartamento());
        }
    }
}