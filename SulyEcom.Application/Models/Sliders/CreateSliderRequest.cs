using Microsoft.AspNetCore.Http;

namespace SulyEcom.Application.Models.Sliders;
public record CreateSliderRequest(string SliderTitle,string SliderDescription,IFormFile SliderFile);
    

