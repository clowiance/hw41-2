using Microsoft.EntityFrameworkCore;

public class AppDbContextTPT : DbContext
{
    public DbSet<Payment> Payments { get; set; }
    public DbSet<CardPayment> CardPayments { get; set; }
    public DbSet<CashPayment> CashPayments { get; set; }
    public DbSet<CryptoPayment> CryptoPayments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=PaymentsTPT;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>().ToTable("Payments");
        modelBuilder.Entity<CardPayment>().ToTable("CardPayments");
        modelBuilder.Entity<CashPayment>().ToTable("CashPayments");
        modelBuilder.Entity<CryptoPayment>().ToTable("CryptoPayments");
    }
}
