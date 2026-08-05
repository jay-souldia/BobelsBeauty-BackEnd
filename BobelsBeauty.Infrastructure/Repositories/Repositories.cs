using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;
using BobelsBeauty.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BobelsBeauty.Infrastructure.Repositories;

// ===== ServiceCategory =====
public class ServiceCategoryRepository : GenericRepository<ServiceCategory>, IServiceCategoryRepository
{
    public ServiceCategoryRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<ServiceCategory>> GetAllWithServicesAsync()
        => await _dbSet.AsNoTracking().Include(c => c.Services)
                       .OrderBy(c => c.DisplayOrder)
                       .ToListAsync();

    public async Task<ServiceCategory?> GetByIdWithServicesAsync(Guid id)
        => await _dbSet.AsNoTracking().Include(c => c.Services.Where(s => s.IsActive))
                       .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IEnumerable<ServiceCategory>> GetActiveWithServicesAsync()
        => await _dbSet.AsNoTracking().Include(c => c.Services.Where(s => s.IsActive))
                       .Where(c => c.IsActive)
                       .OrderBy(c => c.DisplayOrder)
                       .ToListAsync();

    public async Task<bool> ExistsWithNameAsync(string name, Guid? excludeId = null)
        => await _dbSet.AnyAsync(c =>
            c.Name.ToLower() == name.ToLower() &&
            (excludeId == null || c.Id != excludeId.Value));
}

// ===== Service =====
public class ServiceRepository : GenericRepository<Service>, IServiceRepository
{
    public ServiceRepository(BobelsBeautyDbContext context) : base(context) { }

    public override async Task<IEnumerable<Service>> GetAllAsync()
        => await _dbSet.AsNoTracking().Include(s => s.ServiceCategory)
                       .Include(s => s.Images.OrderBy(i => i.DisplayOrder))
                       .OrderByDescending(s => s.CreatedAt)
                       .ToListAsync();

    public async Task<IEnumerable<Service>> GetByCategoryAsync(Guid categoryId)
        => await _dbSet.AsNoTracking().Include(s => s.ServiceCategory)
                       .Include(s => s.Images.OrderBy(i => i.DisplayOrder))
                       .Where(s => s.ServiceCategoryId == categoryId && s.IsActive)
                       .OrderBy(s => s.DisplayOrder)
                       .ToListAsync();

    public async Task<IEnumerable<Service>> GetActiveServicesAsync()
        => await _dbSet.AsNoTracking().Include(s => s.ServiceCategory)
                       .Include(s => s.Images.OrderBy(i => i.DisplayOrder))
                       .Where(s => s.IsActive)
                       .OrderBy(s => s.DisplayOrder)
                       .ToListAsync();

    public async Task<Service?> GetByIdWithDetailsAsync(Guid id)
        => await _dbSet.Include(s => s.ServiceCategory)
                       .Include(s => s.Images.OrderBy(i => i.DisplayOrder))
                       .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<bool> ExistsWithNameAsync(string name, Guid? excludeId = null)
        => await _dbSet.AnyAsync(s =>
            s.Name.ToLower() == name.ToLower() &&
            (excludeId == null || s.Id != excludeId.Value));

    public async Task<Service?> ReplaceImagesAsync(Guid serviceId, IReadOnlyList<string> imageUrls)
    {
        // Supprime les images existantes (état Deleted → DELETE des lignes réelles).
        var existing = await _context.ServiceImages
            .Where(i => i.ServiceId == serviceId)
            .ToListAsync();
        _context.ServiceImages.RemoveRange(existing);

        // Ajoute les nouvelles via DbSet.Add → état « Added » garanti (INSERT),
        // contrairement à l'ajout par navigation qui serait vu comme « Modified ».
        var order = 0;
        foreach (var url in imageUrls.Where(u => !string.IsNullOrWhiteSpace(u)))
        {
            await _context.ServiceImages.AddAsync(new ServiceImage
            {
                ServiceId = serviceId,
                ImageUrl = url,
                DisplayOrder = order++
            });
        }

        // Un seul SaveChanges : persiste aussi les modifications scalaires du service
        // s'il est déjà suivi dans ce même contexte.
        await _context.SaveChangesAsync();

        return await _dbSet.AsNoTracking()
                           .Include(s => s.ServiceCategory)
                           .Include(s => s.Images.OrderBy(i => i.DisplayOrder))
                           .Include(s => s.Reviews)
                           .FirstOrDefaultAsync(s => s.Id == serviceId);
    }
}

// ===== Appointment =====
public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        var startDate = DateOnly.FromDateTime(start);
        var endDate = DateOnly.FromDateTime(end);
        return await _dbSet.Include(a => a.Service).ThenInclude(s => s.ServiceCategory)
                           .Include(a => a.Customer)
                           .Include(a => a.Employee)
                           .Where(a => a.AppointmentDate >= startDate && a.AppointmentDate <= endDate)
                           .OrderBy(a => a.AppointmentDate).ThenBy(a => a.StartTime)
                           .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByCustomerIdAsync(Guid customerId)
        => await _dbSet.Include(a => a.Service)
                       .Where(a => a.CustomerId == customerId)
                       .OrderByDescending(a => a.AppointmentDate)
                       .ToListAsync();

    public async Task<IEnumerable<Appointment>> GetUpcomingAsync()
        => await _dbSet.Include(a => a.Service).ThenInclude(s => s.ServiceCategory)
                       .Include(a => a.Customer)
                       .Include(a => a.Employee)
                       .Where(a => a.AppointmentDate >= DateOnly.FromDateTime(DateTime.UtcNow)
                                && a.Status != AppointmentStatus.Cancelled)
                       .OrderBy(a => a.AppointmentDate).ThenBy(a => a.StartTime)
                       .ToListAsync();

    public async Task<IEnumerable<Appointment>> GetAllWithDetailsAsync()
        => await _dbSet.Include(a => a.Service).ThenInclude(s => s.ServiceCategory)
                       .Include(a => a.Customer)
                       .Include(a => a.Employee)
                       .OrderByDescending(a => a.CreatedAt)
                       .ToListAsync();

    public async Task<Appointment?> GetByIdWithDetailsAsync(Guid id)
        => await _dbSet.Include(a => a.Service).ThenInclude(s => s.ServiceCategory)
                       .Include(a => a.Customer)
                       .Include(a => a.Employee)
                       .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<Appointment?> GetByConfirmationTokenAsync(string token)
        => await _dbSet.Include(a => a.Service)
                       .Include(a => a.Customer)
                       .FirstOrDefaultAsync(a => a.ConfirmationToken == token);

    public async Task<IEnumerable<Appointment>> GetByDateAsync(DateOnly date)
        => await _dbSet.Include(a => a.Service)
                       .Include(a => a.Customer)
                       .Where(a => a.AppointmentDate == date)
                       .OrderBy(a => a.StartTime)
                       .ToListAsync();

    public async Task<decimal> GetTotalPaidByPaymentIntentAsync(string paymentIntentId)
        => await _dbSet.Where(a => a.PaymentIntentId == paymentIntentId)
                       .SumAsync(a => (decimal?)a.AmountPaid) ?? 0m;

    public async Task<bool> HasOverlapAsync(Guid? employeeId, DateOnly date, TimeOnly startTime, TimeOnly endTime)
        => await _dbSet.AnyAsync(a =>
               a.AppointmentDate == date
               && a.Status != AppointmentStatus.Cancelled
               && a.EmployeeId == employeeId
               // chevauchement : début existant < fin demandée ET fin existante > début demandé
               && a.StartTime < endTime && a.EndTime > startTime);
}

// ===== Customer =====
public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<Customer?> GetByEmailAsync(string email)
        => await _dbSet.FirstOrDefaultAsync(c => c.Email == email);

    public async Task<Customer?> GetByUserIdAsync(string userId)
        => await _dbSet.FirstOrDefaultAsync(c => c.UserId == userId);

    public async Task<Customer?> GetByIdWithDetailsAsync(Guid id)
        => await _dbSet.Include(c => c.Appointments).ThenInclude(a => a.Service)
                       .Include(c => c.Orders)
                       .Include(c => c.Reviews)
                       .FirstOrDefaultAsync(c => c.Id == id);
}

// ===== Product =====
public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<Product>> GetActiveProductsAsync()
        => await _dbSet.AsNoTracking().Include(p => p.ProductCategory)
                       .Include(p => p.Images)
                       .Where(p => p.IsActive)
                       .OrderBy(p => p.Name)
                       .ToListAsync();

    public async Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId)
        => await _dbSet.AsNoTracking().Include(p => p.ProductCategory)
                       .Include(p => p.Images)
                       .Where(p => p.ProductCategoryId == categoryId && p.IsActive)
                       .OrderBy(p => p.Name)
                       .ToListAsync();

    public async Task<Product?> GetByIdWithDetailsAsync(Guid id)
        => await _dbSet.Include(p => p.ProductCategory)
                       .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
                       .FirstOrDefaultAsync(p => p.Id == id);
}

// ===== ProductCategory =====
public class ProductCategoryRepository : GenericRepository<ProductCategory>, IProductCategoryRepository
{
    public ProductCategoryRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<ProductCategory>> GetActiveAsync()
        => await _dbSet.Where(c => c.IsActive)
                       .OrderBy(c => c.DisplayOrder)
                       .ToListAsync();
}

// ===== GiftCard =====
public class GiftCardRepository : GenericRepository<GiftCard>, IGiftCardRepository
{
    public GiftCardRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<GiftCard>> GetActiveAsync()
        => await _dbSet.AsNoTracking()
                       .Where(g => g.IsActive)
                       .OrderBy(g => g.Price)
                       .ToListAsync();
}

// ===== Order =====
public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<Order>> GetByCustomerIdAsync(Guid customerId)
        => await _dbSet.Include(o => o.Items)
                       .Where(o => o.CustomerId == customerId)
                       .OrderByDescending(o => o.CreatedAt)
                       .ToListAsync();

    public async Task<Order?> GetByIdWithItemsAsync(Guid id)
        => await _dbSet.Include(o => o.Items)
                       .Include(o => o.Customer)
                       .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Order?> GetByOrderNumberAsync(string orderNumber)
        => await _dbSet.Include(o => o.Items)
                       .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

    public async Task<IEnumerable<Order>> GetAllWithDetailsAsync()
        => await _dbSet.Include(o => o.Items)
                       .Include(o => o.Customer)
                       .OrderByDescending(o => o.CreatedAt)
                       .ToListAsync();

    public async Task<bool> ExistsByPaymentIntentIdAsync(string paymentIntentId)
        => await _dbSet.AnyAsync(o => o.PaymentIntentId == paymentIntentId);
}

// ===== PaymentAttempt =====
public class PaymentAttemptRepository : GenericRepository<PaymentAttempt>, IPaymentAttemptRepository
{
    public PaymentAttemptRepository(BobelsBeautyDbContext context) : base(context) { }

    // Volontairement suivi (pas d'AsNoTracking) : l'appelant modifie le statut puis
    // appelle UpdateAsync.
    public async Task<PaymentAttempt?> GetByPaymentIntentIdAsync(string paymentIntentId)
        => await _dbSet.FirstOrDefaultAsync(a => a.PaymentIntentId == paymentIntentId);

    public async Task<IEnumerable<PaymentAttempt>> GetStaleByStatusAsync(
        PaymentAttemptStatus status, DateTime olderThanUtc)
        => await _dbSet.AsNoTracking()
                       .Where(a => a.Status == status && a.CreatedAt < olderThanUtc)
                       .OrderBy(a => a.CreatedAt)
                       .ToListAsync();
}

// ===== Training =====
public class TrainingRepository : GenericRepository<Training>, ITrainingRepository
{
    public TrainingRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<Training>> GetActiveAsync()
        => await _dbSet.AsNoTracking().Include(t => t.TrainingDates.Where(d => d.IsActive))
                       .Where(t => t.IsActive)
                       .OrderBy(t => t.Name)
                       .ToListAsync();

    public async Task<IEnumerable<Training>> GetAvailableAsync()
        => await _dbSet.AsNoTracking().Include(t => t.TrainingDates.Where(d => d.IsActive && d.AvailableSpots > 0))
                       .Where(t => t.IsActive)
                       .OrderBy(t => t.Name)
                       .ToListAsync();

    public async Task<Training?> GetByIdWithDetailsAsync(Guid id)
        => await _dbSet.Include(t => t.TrainingDates)
                       .Include(t => t.TrainingRequests)
                       .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<bool> ExistsWithNameAsync(string name, Guid? excludeId = null)
        => await _dbSet.AnyAsync(t =>
            t.Name.ToLower() == name.ToLower() &&
            (excludeId == null || t.Id != excludeId.Value));
}

// ===== TrainingRequest =====
public class TrainingRequestRepository : GenericRepository<TrainingRequest>, ITrainingRequestRepository
{
    public TrainingRequestRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<TrainingRequest>> GetByTrainingAsync(Guid trainingId)
        => await _dbSet.Include(r => r.Training)
                       .Where(r => r.TrainingId == trainingId)
                       .OrderByDescending(r => r.CreatedAt)
                       .ToListAsync();

    public async Task<IEnumerable<TrainingRequest>> GetAllWithDetailsAsync()
        => await _dbSet.Include(r => r.Training)
                       .Include(r => r.TrainingDate)
                       .OrderByDescending(r => r.CreatedAt)
                       .ToListAsync();
}

// ===== Review =====
public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    public ReviewRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<Review>> GetByEntityAsync(ReviewEntityType entityType, Guid entityId)
        => await _dbSet.AsNoTracking().Include(r => r.Customer)
                       .Where(r => r.EntityType == entityType && r.EntityId == entityId
                                && r.Status == ReviewStatus.Approved)
                       .OrderByDescending(r => r.CreatedAt)
                       .ToListAsync();

    public async Task<IEnumerable<Review>> GetApprovedAsync()
        => await _dbSet.AsNoTracking().Include(r => r.Customer)
                       .Where(r => r.Status == ReviewStatus.Approved)
                       .OrderByDescending(r => r.CreatedAt)
                       .ToListAsync();

    public async Task<IEnumerable<Review>> GetPendingAsync()
        => await _dbSet.Include(r => r.Customer)
                       .Where(r => r.Status == ReviewStatus.Pending)
                       .OrderByDescending(r => r.CreatedAt)
                       .ToListAsync();

    public async Task<double> GetAverageRatingAsync(ReviewEntityType entityType, Guid entityId)
    {
        var reviews = await _dbSet
            .Where(r => r.EntityType == entityType && r.EntityId == entityId && r.Status == ReviewStatus.Approved)
            .ToListAsync();
        return reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0;
    }

    public async Task<int> GetReviewCountAsync(ReviewEntityType entityType, Guid entityId)
        => await _dbSet.CountAsync(r => r.EntityType == entityType && r.EntityId == entityId
                                     && r.Status == ReviewStatus.Approved);
}

// ===== Notification =====
public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
{
    public NotificationRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<Notification>> GetPendingAsync()
        => await _dbSet.Where(n => !n.IsSent)
                       .OrderBy(n => n.CreatedAt)
                       .ToListAsync();

    public async Task<IEnumerable<Notification>> GetByEntityAsync(Guid entityId)
        => await _dbSet.Where(n => n.RelatedEntityId == entityId)
                       .OrderByDescending(n => n.CreatedAt)
                       .ToListAsync();
}

// ===== OpeningHour (pas de GenericRepository, clé int) =====
public class OpeningHourRepository : IOpeningHourRepository
{
    private readonly BobelsBeautyDbContext _context;

    public OpeningHourRepository(BobelsBeautyDbContext context) => _context = context;

    public async Task<IEnumerable<OpeningHour>> GetAllAsync()
        => await _context.OpeningHours.OrderBy(h => h.DayOfWeek).ToListAsync();

    public async Task<OpeningHour?> GetByDayOfWeekAsync(int dayOfWeek)
        => await _context.OpeningHours.FirstOrDefaultAsync(h => h.DayOfWeek == dayOfWeek);

    public async Task UpdateAsync(OpeningHour openingHour)
    {
        _context.OpeningHours.Update(openingHour);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAllAsync(IEnumerable<OpeningHour> openingHours)
    {
        _context.OpeningHours.UpdateRange(openingHours);
        await _context.SaveChangesAsync();
    }
}

// ===== BlockedSlot =====
public class BlockedSlotRepository : GenericRepository<BlockedSlot>, IBlockedSlotRepository
{
    public BlockedSlotRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<BlockedSlot>> GetByDateRangeAsync(DateTime start, DateTime end)
        => await _dbSet.Where(b => b.StartDateTime < end && b.EndDateTime > start)
                       .OrderBy(b => b.StartDateTime)
                       .ToListAsync();
}

// ===== Employee =====
public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<Employee>> GetActiveEmployeesAsync()
        => await _dbSet.AsNoTracking()
                 .Where(e => e.IsActive)
                 .OrderBy(e => e.DisplayOrder)
                 .ThenBy(e => e.LastName)
                 .ToListAsync();

    public async Task<bool> ExistsWithEmailAsync(string email, Guid? excludeId = null)
        => await _dbSet.AnyAsync(e =>
            e.Email != null &&
            e.Email.ToLower() == email.ToLower() &&
            (excludeId == null || e.Id != excludeId.Value));
}

// ===== ContactRequest =====
public class ContactRequestRepository : GenericRepository<ContactRequest>, IContactRequestRepository
{
    public ContactRequestRepository(BobelsBeautyDbContext context) : base(context) { }

    public async Task<IEnumerable<ContactRequest>> GetUnreadAsync()
        => await _dbSet.Where(c => !c.IsRead)
                       .OrderByDescending(c => c.CreatedAt)
                       .ToListAsync();
}

// ===== NotificationSettings (pas de GenericRepository, clé int, table singleton) =====
public class NotificationSettingsRepository : INotificationSettingsRepository
{
    private readonly BobelsBeautyDbContext _context;

    public NotificationSettingsRepository(BobelsBeautyDbContext context) => _context = context;

    public async Task<NotificationSettings?> GetAsync()
        => await _context.NotificationSettings.FirstOrDefaultAsync();

    public async Task UpdateAsync(NotificationSettings settings)
    {
        _context.NotificationSettings.Update(settings);
        await _context.SaveChangesAsync();
    }
}
