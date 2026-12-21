using Microsoft.AspNetCore.Http;

namespace SulyEcom.Application.Models.Sliders;
public record UpdateSliderRequest(string SliderTitle,string SliderDescription,IFormFile? SliderFile);
