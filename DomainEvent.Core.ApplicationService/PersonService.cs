using DomainEvent.Core.Domain;
using DomainEvent.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DomainEvent.Core.ApplicationService
{
    public class PersonService
    {
        private readonly Context _context;

        public PersonService(Context context)
        {
            _context = context;
        }
        public async Task AddPerson(string firstName, string lastName)
        {
            var person = new Person(firstName, lastName);
            await _context.People.AddAsync(person);
            await _context.SaveChangesAsync();
        }

        public async Task SetFirstName(long id, string firstName)
        {
            var person = await _context.People.FirstOrDefaultAsync(c => c.Id == id);
            person.ChangeFirstName(firstName);
            await _context.SaveChangesAsync();
        }
        public async Task SetLastName(long id, string lastName) 
        {
            var person = await _context.People.FirstOrDefaultAsync(c => c.Id == id);
            person.ChangeLastName(lastName);
            await _context.SaveChangesAsync();
        }
    }
}
