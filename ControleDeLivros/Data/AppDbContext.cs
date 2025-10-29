using ControleDeLivros.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections;

namespace ControleDeLivros.Data
{
    public class AppDbContext : DbContext
    {
        internal IEnumerable categorias;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
        public DbSet<Livro> Livros { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
    }

}