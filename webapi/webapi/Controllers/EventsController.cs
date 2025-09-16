using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {

        public static List<Event> Events = new List<Event> { new Event { Id = 1, Title = "sdf", Start = new DateTime() } };

        // GET: api/<EventsController>
        [HttpGet]
        public IEnumerable<Event> Get()
        {
            return Events;
        }

        // GET api/<EventsController>/5
        [HttpGet("{id}")]
        public Event Get(int id)
        {
            return Events.Find(e => e.Id == id);
        }

        // POST api/<EventsController>
        [HttpPost]
        public void Post([FromBody] Event value)
        {
            Events.Add(value);
        }

        // PUT api/<EventsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Event value)
        {
            Event val = Events.Find(e => e.Id == id);
            val.Start = value.Start;
            val.Title = value.Title;
            val.End = value.End;
        }

        // DELETE api/<EventsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            Events.Remove(Events.Find(e => e.Id == id));
        }
    }
}
