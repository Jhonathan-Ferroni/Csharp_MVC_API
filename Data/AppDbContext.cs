using CsharpAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CsharpAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options){}

        public DbSet<Personagem> BreakingBad{get; set;}
    }
}