using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.Interfaces.Repositories.Coupons;
using SulyEcom.Domain.Entities.Coupons;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Coupons
{
    public class CouponRepository : BaseRepository<Coupon>, ICouponRepository
    {
        public CouponRepository(AppDbContext _Db) : base(_Db) { }

        public Task<Coupon?> GetCoupon(string CouponCode) => 
            _Db.Coupons.Where(_ => _.CouponCode == CouponCode)
            .Include(_ => _.CouponCategories!)
                .ThenInclude(_ => _.Category)
                    .ThenInclude(_ => _.SubCategories)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }
}
