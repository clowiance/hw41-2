using Microsoft.EntityFrameworkCore;

public class AppDbContextTPH : DbContext
{
    public DbSet<Payment> Payments { get; set; }
    public DbSet<CardPayment> CardPayments { get; set; }
    public DbSet<CashPayment> CashPayments { get; set; }
    public DbSet<CryptoPayment> CryptoPayments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=PaymentsTPH;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>()
            .HasDiscriminator<string>("PaymentType")
            .HasValue<CardPayment>("Card")
            .HasValue<CashPayment>("Cash")
            .HasValue<CryptoPayment>("Crypto");
    }
}
