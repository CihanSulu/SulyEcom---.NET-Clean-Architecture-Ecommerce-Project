using SulyEcom.Application.Interfaces.Repositories.Coupons;
using SulyEcom.Domain.Entities.Coupons;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Coupons
{
    public class CouponCategoryRepository : BaseRepository<CouponCategory>, ICouponCategoryRepository
    {
        public CouponCategoryRepository(AppDbContext _Db) : base(_Db) { }
    }
}
