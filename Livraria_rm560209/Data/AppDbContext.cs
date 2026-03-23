using Livraria_rm560209.Models;
using Microsoft.EntityFrameworkCore;

namespace Livraria_rm560209.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Livro> Livros { get; set; }
    }
}