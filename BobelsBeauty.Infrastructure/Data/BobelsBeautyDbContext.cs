using BobelsBeauty.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace BobelsBeauty.Infrastructure.Data;

public class BobelsBeautyDbContext : IdentityDbContext<ApplicationUser>
{
    public BobelsBeautyDbContext(DbContextOptions<BobelsBeautyDbContext> options)
        : base(options) { }

    // Prestations
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<ServiceImage> ServiceImages => Set<ServiceImage>();

    // Clients
    public DbSet<Customer> Customers => Set<Customer>();

    // Rendez-vous
    public DbSet<Appointment> Appointments => Set<Appointment>();

    // Produits
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();

    // Cartes cadeaux
    public DbSet<GiftCard> GiftCards => Set<GiftCard>();

    // Commandes
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    // Paiements
    public DbSet<PaymentAttempt> PaymentAttempts => Set<PaymentAttempt>();

    // Formations
    public DbSet<Training> Trainings => Set<Training>();
    public DbSet<TrainingDate> TrainingDates => Set<TrainingDate>();
    public DbSet<TrainingRequest> TrainingRequests => Set<TrainingRequest>();

    // Avis
    public DbSet<Review> Reviews => Set<Review>();

    // Notifications
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationSettings> NotificationSettings => Set<NotificationSettings>();

    // Horaires & Créneaux
    public DbSet<OpeningHour> OpeningHours => Set<OpeningHour>();
    public DbSet<BlockedSlot> BlockedSlots => Set<BlockedSlot>();

    // Employés
    public DbSet<Employee> Employees => Set<Employee>();

    // Contact
    public DbSet<ContactRequest> ContactRequests => Set<ContactRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
