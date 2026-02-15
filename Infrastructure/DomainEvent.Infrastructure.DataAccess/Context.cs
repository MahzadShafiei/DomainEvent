using DomainEvent.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace DomainEvent.Infrastructure.DataAccess
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        public DbSet<Person> People { get; set; }
    }
}
