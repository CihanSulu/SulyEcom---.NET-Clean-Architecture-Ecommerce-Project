using SulyEcom.Application.DTO.Features.Locations;

namespace SulyEcom.Application.DTO.Base
{
    public class BaseReceiverDto
    {
        public string ReceiverName { get; set; } = default!;
        public string ReceiverSurname { get; set; } = default!;
        public string ReceiverPhone { get; set; } = default!;
        public string ReceiverEmailAddress { get; set; } = default!;
        public CityDto ReceiverCity { get; set; } = default!;
        public int ReceiverCityID { get; set; }
        public DistrictDto ReceiverDistrict { get; set; } = default!;
        public int ReceiverDistrictID { get; set; }
        public string ReceiverFullAddress { get; set; } = default!;
    }
}
