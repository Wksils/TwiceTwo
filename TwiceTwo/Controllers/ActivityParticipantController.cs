using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwiceTwo.Models;
using TwiceTwo.Models.Services;

namespace TwiceTwo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ActivityParticipantController : ControllerBase
    {
        private readonly TwiceTwoContext db;
        private readonly ActivityParticipantService service;

        public ActivityParticipantController(TwiceTwoContext db)
        {
            this.db = db;
            service = new ActivityParticipantService(db);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActivityParticipant>>> GetAll()
        {
            return Ok(await service.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ActivityParticipant>> GetById(int id)
        {
            var activity = service.Get(id).Result;
            return activity == null ? NotFound(new { message = "не найдено" }) : Ok(activity);
        }
        [HttpPost]
        public async Task<ActionResult<ActivityParticipant>> Create([FromBody] ActivityParticipant activity)
        {
            if (service.Create(activity))
                return CreatedAtAction(nameof(GetById), new { id = activity.ActivityId }, activity);
            return BadRequest();
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<ActivityParticipant>> Update(int id, [FromBody] ActivityParticipant activity)
        {
            if (activity.ActivityId != id) return BadRequest();
            if (service.Update(id, activity))
                return Ok();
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
