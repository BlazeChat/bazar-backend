using BazarAPI.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BazarAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminRepository _repository;


        public AdminController(IAdminRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("GetAllCustomers")]
        public async Task<IActionResult> GetAllCustomers( [FromQuery] int? userId,[FromQuery] string? name)
        {
            var data = await _repository.GetAllCustomersAsync(userId, name);
            return Ok(data);
        }
    }
}
