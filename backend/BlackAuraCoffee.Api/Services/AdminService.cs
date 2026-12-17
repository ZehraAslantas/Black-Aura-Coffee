using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Entities.Enums;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BlackAuraCoffee.Api.Services;

public class AdminService : IAdminService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IOrderRepository _orderRepository;
    private const int LowStockThreshold = 5;
    private readonly ILogger<AdminService> _logger;

    public AdminService(IProductRepository productRepository, ICategoryRepository categoryRepository, IUserRepository userRepository, IPasswordHasher<User> passwordHasher, IOrderRepository orderRepository, ILogger<AdminService> logger)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task SetAvailabilityAsync(int productId, bool isAvailable)
    {
        var product = await _productRepository.GetByIdAsync(productId)
            ?? throw new NotFoundException("Ürün Bulunamadı.");

        product.IsAvailable = isAvailable;

        await _productRepository.SaveChangesAsync();
    }
    public async Task UpdateStockAsync(int productId, int stockQuantity)
    {
        var product = await _productRepository.GetByIdAsync(productId) 
            ?? throw new NotFoundException("Ürün Bulunamadı.");

        if(product.StockQuantity == null)
        {
            throw new BadRequestException("Bu ürünün stoğu takip edilmiyor");
        }
        product.StockQuantity = stockQuantity;
         await _productRepository.SaveChangesAsync();
    }
    public async Task UpdatePriceAsync(int sizeId, decimal price)
    {
        var size = await _productRepository.GetSizeByIdAsync(sizeId)
            ?? throw new NotFoundException("Ürün boyutu bulunamadı.");
         size.Price = price;
        await _productRepository.SaveChangesAsync();
    }

    public async Task<List<AdminProductDto>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return products.Select(ToAdminProductDto).ToList();
    }

    private static AdminProductDto ToAdminProductDto(Product product)
    {
        var sizes = product.Sizes
            .Select(s => new ProductSizeDto(s.Id, s.Name, s.Label, s.Price))
            .ToList();

        return new AdminProductDto(
            product.Id,
            product.Name,
            product.Category.Name,
            product.IsAvailable,
            product.StockQuantity,
            sizes);
    }
    public async Task<AdminProductDto> CreateProductAsync(CreateProductRequestDto request)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId)
            ?? throw new NotFoundException("Kategori bulunamadı.");

        var optionIds = request.OptionIds.Distinct().ToList();
        var options = await _productRepository.GetOptionsByIdsAsync(optionIds);

        if (options.Count != optionIds.Count)
            throw new BadRequestException("Seçeneklerden biri geçersiz.");

        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId,
            StockQuantity = request.StockQuantity,
            IsAvailable = true,
            Sizes = request.Sizes
                .Select(s => new ProductSize { Name = s.Name, Price = s.Price })
                .ToList(),
            ProductOptions = optionIds
                .Select(id => new ProductOption { OptionId = id })
                .ToList()
        };

        await _productRepository.AddAsync(product);

        product.Category = category;
        return ToAdminProductDto(product);
    }

    private static StaffDto ToStaffDto(User user)
    {
        return new StaffDto(user.Id, user.FirstName, user.LastName, user.Email, user.Phone, user.IsActive);
    }
    public async Task<StaffDto> CreateStaffAsync(RegisterRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _userRepository.ExistByEmailAsync(email))
        {
            throw new ConflictException("Bu e-posta zaten kayıtlı");
        }

        if (await _userRepository.ExistByPhoneAsync(request.Phone))
        {
            throw new ConflictException("Bu telefon numarası zaten kayıtlı");
        }

        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            Role = UserRole.Kasa,
            MustChangePassword = true
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
        await _userRepository.AddAsync(user);
        _logger.LogInformation("Yeni personel eklendi. Kullanıcı: {UserId}, Rol: {Role}", user.Id, user.Role);

        return ToStaffDto(user);
    }
    private async Task<User> GetStaffMemberAsync(int staffId)
    {
        var staff = await _userRepository.GetByIdAsync(staffId);
        if((staff == null) || (staff.Role != UserRole.Kasa))
        {
            throw new NotFoundException("Barista bulunamadı.");
        }
        return staff;
    }

    public async Task<List<StaffDto>> GetStaffAsync()
    {
        var staff = await _userRepository.GetByRoleAsync(UserRole.Kasa);
        return staff.Select(ToStaffDto).ToList();
    }
    public async Task DeactivateStaffAsync(int id)
    {
        var staff = await GetStaffMemberAsync(id);
        staff.IsActive = false;
        await _userRepository.SaveChangesAsync();
        _logger.LogInformation("Personel {UserId} pasif yapıldı", id);
    }

    public async Task ActivateStaffAsync(int id)
    {
        var staff = await GetStaffMemberAsync(id);
        staff.IsActive = true;
        await _userRepository.SaveChangesAsync();
        _logger.LogInformation("Personel {UserId} aktif yapıldı", id);
    }

    public async Task ResetStaffPasswordAsync(int id, string newPassword)
    {
        var staff = await GetStaffMemberAsync(id);
        staff.PasswordHash = _passwordHasher.HashPassword(staff, newPassword);
        staff.MustChangePassword = true;
        await _userRepository.SaveChangesAsync();
        _logger.LogInformation("Personel {UserId} şifresi yönetici tarafından sıfırlandı", id);

    }

    public async Task<DailyReportDto> GetDailyReportAsync(DateOnly date)
    {
        var startUtc = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue).AddHours(-3), DateTimeKind.Utc);
        var endUtc = startUtc.AddDays(1);

        var orders = await _orderRepository.GetByDateRangeAsync(startUtc, endUtc);
        var validOrders = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();
        var cancelledCount = orders.Count - validOrders.Count;
        var totalRevenue = validOrders.Sum(o => o.TotalAmount);

        var productSales = validOrders
            .SelectMany(o => o.OrderItems)
            .GroupBy(oi => oi.ProductName)
            .Select(g => new ProductSalesDto(
                g.Key,
                g.First().Product?.Category.Name ?? "Bilinmiyor",
                g.Sum(oi => oi.Quantity),
                g.Sum(oi => oi.LineTotal)))
            .OrderByDescending(ps => ps.Quantity)
            .ToList();

        var products = await _productRepository.GetAllAsync();
        var stockAlerts = products
            .Where(p => p.StockQuantity != null && p.StockQuantity <= LowStockThreshold)
            .OrderBy(p => p.StockQuantity)
            .Select(p => new StockAlertDto(p.Id, p.Name, p.StockQuantity!.Value))
            .ToList();

        return new DailyReportDto(date, validOrders.Count, cancelledCount, totalRevenue, productSales, stockAlerts);
    }
}