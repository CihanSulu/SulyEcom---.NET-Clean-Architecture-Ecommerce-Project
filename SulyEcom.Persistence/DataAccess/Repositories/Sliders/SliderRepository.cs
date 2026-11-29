using SulyEcom.Application.Interfaces.Repositories.Sliders;
using SulyEcom.Domain.Entities.Sliders;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Sliders
{
    public class SliderRepository : BaseRepository<Slider>,ISliderRepository
    {
        public SliderRepository(AppDbContext _Db) : base(_Db) { }
    }
}
