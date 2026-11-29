using Microsoft.EntityFrameworkCore;
using SulyEcom.Domain.Entities.Categories;
using SulyEcom.Domain.Entities.Coupons;
using SulyEcom.Domain.Entities.Locations;
using SulyEcom.Domain.Entities.Orders;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Domain.Entities.Users;
using System.Reflection;

namespace SulyEcom.Persistence.DataAccess.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<UserAddress> UserAddressies { get; set; }
        public DbSet<UserCart> UserCarts { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public DbSet<UserWishList> UserWishLists { get; set; }
        public DbSet<UserForgotPassword> UserForgotPasswords { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<ProductComment> ProductComments { get; set; }
        public DbSet<ProductDiscount> ProductDiscounts { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<CouponLog> CouponLogs { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<District> Districts { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
