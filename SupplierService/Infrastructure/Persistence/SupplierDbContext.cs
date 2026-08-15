using Microsoft.EntityFrameworkCore;
using SupplierService.Domain.Entities;

namespace SupplierService.Infrastructure.Persistence
{
    public class SupplierDbContext : DbContext
    {
        public SupplierDbContext(DbContextOptions<SupplierDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
        public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
        public DbSet<Produto> Produtos => Set<Produto>();
        public DbSet<Entrega> Entregas => Set<Entrega>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Fornecedor>().ToTable("Fornecedores");
            modelBuilder.Entity<Produto>().ToTable("Produtos");
            modelBuilder.Entity<Entrega>().ToTable("Entregas");

            //Especifica o tipo de decimal para a propriedade Preco do Produto
            modelBuilder.Entity<Produto>()
                .Property(p => p.Preco)
                .HasColumnType("decimal(18,2)");
        }

    }
}