namespace SulyEcom.Domain.Entities.Locations
{
    public class District
    {
        public int DistrictID { get; set; }
        public City City { get; set; } = default!;
        public int DistrictCityID { get; set; }
        public string DistrictName { get; set; } = default!;
    }
}
