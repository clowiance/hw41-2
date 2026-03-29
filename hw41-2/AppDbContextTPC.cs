using Microsoft.EntityFrameworkCore;

public class AppDbContextTPC : DbContext
{
    public DbSet<Payment> Payments { get; set; }
    public DbSet<CardPayment> CardPayments { get; set; }
    public DbSet<CashPayment> CashPayments { get; set; }
    public DbSet<CryptoPayment> CryptoPayments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=PaymentsTPC;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>().UseTpcMappingStrategy();
    }
}
