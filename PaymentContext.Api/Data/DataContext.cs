using Microsoft.EntityFrameworkCore;
using PaymentContext.Domain.Entities;

namespace PaymentContext.Api.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(x =>
            {
                x.ToTable("Students");
                x.HasKey(s => s.Id);
                x.Ignore(s => s.Notifications);
                x.OwnsOne(s => s.Name, n => n.Ignore(n => n.Notifications));
                x.OwnsOne(s => s.Document, d => d.Ignore(d => d.Notifications));
                x.OwnsOne(s => s.Email, e => e.Ignore(e => e.Notifications));
                x.OwnsOne(s => s.Address, a => a.Ignore(a => a.Notifications));
            });

            modelBuilder.Entity<Subscription>(x =>
            {
                x.ToTable("Subscriptions");
                x.HasKey(s => s.Id);
                x.Ignore(s => s.Notifications);
            });

            modelBuilder.Entity<Payment>(x =>
            {
                x.ToTable("Payments");
                x.HasKey(p => p.Id);
                x.Ignore(p => p.Notifications);
                x.OwnsOne(p => p.Document, d => d.Ignore(d => d.Notifications));
                x.OwnsOne(p => p.Address, a => a.Ignore(a => a.Notifications));
                x.OwnsOne(p => p.Email, e => e.Ignore(e => e.Notifications));
            });

            modelBuilder.Entity<BoletoPayment>().ToTable("Payments");
            modelBuilder.Entity<CreditCardPayment>().ToTable("Payments");
            modelBuilder.Entity<PaypalPayment>().ToTable("Payments");
        }
    }
}