using Microsoft.EntityFrameworkCore;
using Projeto_Estagio.Models;

namespace Projeto_Estagio.Data
{
    public class BancoContext : DbContext
    {
        public BancoContext(DbContextOptions<BancoContext> options) : base(options)
        {
        }
        public DbSet<Fornecedor> Fornecedores { get; set; } = null!;
    }
}
