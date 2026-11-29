using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Sliders
{
    public class Slider : IBaseEntity
    {
        public int SliderID { get; set; }
        public string? SliderTitle { get; set; }
        public string? SliderDescription { get; set; }
        public string? SliderUrl { get; set; }
        public int SliderRanking { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
