using ApontamentoHorasAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ApontamentoHorasAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Apontamento> apontamentos { get; set; }
    }


}
