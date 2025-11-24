using LojaDeVeiculos.Models;
using Microsoft.EntityFrameworkCore;

namespace LojaDeVeiculos.Data
{
    public class LojaContext : DbContext
    {
        public LojaContext(DbContextOptions<LojaContext> options) : base(options)
        {

        }

        public DbSet<Veiculo> Veiculos { get; set; }
    }
}
