using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwiceTwo.Models;
using TwiceTwo.Models.Services;

namespace TwiceTwo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InterestController : ControllerBase
    {
        private readonly TwiceTwoContext db;
        private readonly InterestService service;

        public InterestController(TwiceTwoContext db)
        {
            this.db = db;
            service = new InterestService(db);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Interest>>> GetAll()
        {
            return Ok(await service.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Interest>> GetById(int id)
        {
            var interest = service.Get(id).Result;
            return interest == null ? NotFound(new {message = "интерес не найден"}) : Ok();
        }
        [HttpPost]
        public async Task<ActionResult<Interest>> Create([FromBody] Interest interest)
        {
            if (service.Create(interest))
                return CreatedAtAction(nameof(GetById), new { id = interest.InterestId }, interest);
            return BadRequest();
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Interest>> Update(int id, [FromBody] Interest interest)
        {
            if (interest.InterestId != id) return BadRequest();
            if (service.Update(id, interest))
                return Ok(interest);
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
