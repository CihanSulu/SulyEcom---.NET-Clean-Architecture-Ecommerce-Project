using SulyEcom.Application.DTO.Base;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Application.DTO.Features.Slider
{
    public class SliderDTO : IBaseDTO
    {
        public int SliderID { get; set; }
        public string? SliderTitle { get; set; }
        public string? SliderDescription { get; set; }
        public string? SliderUrl { get; set; }
        public int SliderRanking { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
