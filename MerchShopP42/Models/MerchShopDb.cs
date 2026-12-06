using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MerchShopP42.Models;

/*
 * 
 * DbContext
 *     |
 * IdentityDbContext<AppUser>
 *     |
 * MerchShopDb
 * 
 */

public class MerchShopDb: IdentityDbContext<AppUser>
{
    public MerchShopDb(DbContextOptions<MerchShopDb> options) : base(options)
    {
    }

    public virtual DbSet<Product> Products { get; set; } = null!;
    public virtual DbSet<Order> Orders { get; set; } = null!;
    public virtual DbSet<OrderItem> OrderItems { get; set; } = null!;
}
