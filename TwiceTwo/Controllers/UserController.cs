using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwiceTwo.Models;
using TwiceTwo.Models.Services;

namespace TwiceTwo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly TwiceTwoContext db;
        private readonly UserService service;

        public UserController(TwiceTwoContext db)
        {
            this.db = db;
            service = new UserService(db);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            return Ok(await service.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            var user = service.Get(id).Result;
            return user == null ? NotFound(new { message = "пользователь не найден" }) : Ok();
        }
        [HttpPost]
        public async Task<ActionResult<User>> Create([FromBody] User user)
        {
            if (service.Create(user))
                return CreatedAtAction(nameof(GetById), new { id = user.UserId }, user);
            return BadRequest();
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<User>> Update(int id, [FromBody] User user)
        {
            if (user.UserId != id) return BadRequest();
            if (service.Update(id, user))
                return Ok(user);
            return NotFound();
        }
        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            if (service.Delete(id))
                return NoContent();
            return NotFound();
        }
    }
}
