using DomainEvent.Core.ApplicationService;
using Microsoft.AspNetCore.Mvc;

namespace DomainEvent.EndPoint.Api.Controllers
{
    public class PersonController : Controller
    {
        private readonly PersonService _personService;

        public PersonController(PersonService personService)
        {
            _personService = personService;
        }

        [HttpPost("/CreatePerson")]
        public async Task<IActionResult> Create(string firstName, string lastName)
        {
            await _personService.AddPerson(firstName, lastName);
            return Ok();
        }

        [HttpPut("/ChangeFirstName")]
        public async Task<IActionResult> ChangeFirstName(long id, string firstName)
        {
            await _personService.SetFirstName(id, firstName);
            return Ok();
        }

        [HttpPut("/ChangeLastName")]
        public async Task<IActionResult> ChangeLastName(long id, string lastName)
        {
            await _personService.SetLastName(id, lastName);
            return Ok();
        }
    }
}
