using Inovasys.Api.Data.Repositories.Interfaces;
using Inovasys.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace Inovasys.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository userRepository;

        public UsersController(IUserRepository _userRepository)
        {
            userRepository = _userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await userRepository.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await userRepository.GetByIdAsync(id);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserModel requestUser)
        {
            if (!IsValid(requestUser))
                return BadRequest("Name, Username and Email are required.");

            User? user = await userRepository.CreateAsync(requestUser);

            if (user is null)
            {
                return BadRequest("Something went wrong while creating new user!"); 
            }

            return CreatedAtAction(nameof(GetById), new { user.Id }, user);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] User user)
        {
            if (!IsValid(user))
                return BadRequest("Name, Username and Email are required.");

            user.Id = id;

            var updatedUser = await userRepository.UpdateAsync(user);

            if (updatedUser == null)
                return NotFound();

            return Ok(updatedUser);
        }

        private static bool IsValid(CreateUserModel user)
        {
            return !string.IsNullOrWhiteSpace(user.Name)
                && !string.IsNullOrWhiteSpace(user.Username)
                && !string.IsNullOrWhiteSpace(user.Email);
        }
        private static bool IsValid(User user)
        {
            return !string.IsNullOrWhiteSpace(user.Name)
                && !string.IsNullOrWhiteSpace(user.Username)
                && !string.IsNullOrWhiteSpace(user.Email);
        }

    }
}
