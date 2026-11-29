using SulyEcom.Application.Interfaces.Repositories.Coupons;
using SulyEcom.Domain.Entities.Coupons;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Coupons
{
    public class CouponLogRepository : BaseRepository<CouponLog>, ICouponLogRepository
    {
        public CouponLogRepository(AppDbContext _Db) : base(_Db) { }
    }
}
