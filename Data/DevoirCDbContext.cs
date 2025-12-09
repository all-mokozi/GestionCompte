using Microsoft.EntityFrameworkCore;
namespace DevoirC_
{
    public class DevoirCDbContext : DbContext
    {
        public DevoirCDbContext(DbContextOptions<DevoirCDbContext> options) : base(options)
        {
        }

        public DbSet<Compte> Comptes { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
   
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Compte>().ToTable("comptes");
            modelBuilder.Entity<Compte>().HasKey(c => c.Id);
            modelBuilder.Entity<Compte>().Property(c => c.NumCompte).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Compte>().Property(c => c.Solde).HasPrecision(18, 2);
            modelBuilder.Entity<Compte>().Property(c => c.Type).HasConversion<string>().HasMaxLength(50);
            modelBuilder.Entity<Compte>().Property(c => c.Statut).HasConversion<string>().HasMaxLength(50);
            modelBuilder.Entity<Compte>().HasMany(c => c.Transactions)
                .WithOne(t => t.Compte)
                .HasForeignKey(t => t.CompteId)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<Transaction>().ToTable("transactions");
            modelBuilder.Entity<Transaction>().HasKey(t => t.Id);
            modelBuilder.Entity<Transaction>().Property(t => t.Type).HasConversion<string>().HasMaxLength(50);
            modelBuilder.Entity<Transaction>().Property(t => t.Montant).HasPrecision(18, 2);
            modelBuilder.Entity<Transaction>().Property(t => t.SoldeApres).HasPrecision(18, 2);
            modelBuilder.Entity<Transaction>().Property(t => t.Description).HasMaxLength(500);
            modelBuilder.Entity<Transaction>().Property(t => t.CompteId).IsRequired();

        
        }
        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     if (!optionsBuilder.IsConfigured)
        //     {
        //         optionsBuilder.UseNpgsql("Host=localhost;Database=DevoirC;Username=postgres;");

        //     }

        // }

    }
}