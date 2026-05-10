using Microsoft.EntityFrameworkCore;
using BewerbungsHelfer.Models;

namespace BewerbungsHelfer.Models
{
    public class BewerbungContext : DbContext
    {
        public DbSet<Bewerbung> Bewerbungen { get; set; }
        public DbSet<Ansprechpartner> Ansprechpartner { get; set; } = default!;
        public DbSet<Unternehmen> Unternehmen { get; set; } = default!;

        public BewerbungContext(DbContextOptions options) : base(options)
        {

        }
        
        
    }
}
