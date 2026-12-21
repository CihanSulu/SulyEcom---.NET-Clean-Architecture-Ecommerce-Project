using Microsoft.AspNetCore.Http.Features;
using SulyEcom.API.Exceptions;
using SulyEcom.API.Filters;
using SulyEcom.Application.Extensions;
using SulyEcom.Persistence.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers(opt =>
{
    opt.Filters.Add<ValidationFilter>();
    opt.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;//Default validatoný kapat.
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddJwtServices(builder.Configuration);
builder.Services.AddApplicationServices(builder.Configuration);

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 35 * 1024 * 1024; 
});
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 35 * 1024 * 1024; 
});

var app = builder.Build();
app.UseExceptionHandler(x => { });
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
