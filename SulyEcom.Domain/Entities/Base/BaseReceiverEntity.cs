using SulyEcom.Domain.Entities.Locations;

namespace SulyEcom.Domain.Entities.Base
{
    public class BaseReceiverEntity
    {
        public string ReceiverName { get; set; } = default!;
        public string ReceiverSurname { get; set; } = default!;
        public string ReceiverPhone { get; set; } = default!;
        public string ReceiverEmailAddress { get; set; } = default!;
        public City ReceiverCity { get; set; } = default!;
        public int ReceiverCityID { get; set; }
        public District ReceiverDistrict { get; set; } = default!;
        public int ReceiverDistrictID { get; set; }
        public string ReceiverFullAddress { get; set; } = default!;
    }
}
