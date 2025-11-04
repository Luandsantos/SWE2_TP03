using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TP03.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Produto> Produtos { get; set; }
    }
}
