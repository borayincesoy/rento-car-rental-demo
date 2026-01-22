using System.Data.Entity;
using Rento.Models;

namespace Rento.Data
{
    public class RentoContext : DbContext
    {
        public RentoContext() : base("name=RentoContext") { }

        public DbSet<Car> Cars { get; set; }
    }
}
