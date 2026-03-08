using Backend.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controller
{
    [Route("api/people")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private static List<People> people = new List<People>();

        [HttpGet]
        public ActionResult<List<People>> GetAll() => people;

        [HttpGet("{id}")]
        public ActionResult<People> GetbyId(int id)
        {
            var person = people.FirstOrDefault(p => p.Id == id);

            return person != null ? Ok(person) : NotFound("User details not found");
        }

        [HttpPost]
        public ActionResult<People> Create(People newPerson)
        {
            newPerson.Id = people.Count + 1;
            people.Add(newPerson);
            return CreatedAtAction(nameof(GetbyId), new {id = newPerson.Id}, newPerson);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, People updatePersonInfo)
        {
            var person = people.FirstOrDefault(p => p.Id == id);
            if(person == null) return NotFound();

            person.Surname = updatePersonInfo.Surname;
            person.Lastname = updatePersonInfo.Lastname;
            return Ok(person);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var person = people.FirstOrDefault(p => p.Id == id);
            if(person == null) return NotFound();
            people.Remove(person);
            return NoContent();
        }

    }
}
