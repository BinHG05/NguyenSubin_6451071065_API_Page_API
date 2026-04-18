using BaiKT3.Api.Options;
using BaiKT3.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<FacebookGraphApiOptions>(
    builder.Configuration.GetSection(FacebookGraphApiOptions.SectionName));

builder.Services.AddHttpClient<FacebookGraphApiService>();
builder.Services.AddControllers();

var app = builder.Build();

app.UseStaticFiles();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
