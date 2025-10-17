using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Test.Domain.Entities;
using TestAPI.ApplicationServices;
using TestAPI.Command;

namespace TestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly TestServices _testServices;

        public UsersController(TestServices testServices)
        {
            _testServices = testServices;
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(CreateUserCommand createUser)
        {
            await _testServices.HandleCommand(createUser);
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserId(Guid id)
        {
            var response = await _testServices.GetUser(id);
            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _testServices.GetUsersAsync();
            return Ok(users);
        }
    }
}
