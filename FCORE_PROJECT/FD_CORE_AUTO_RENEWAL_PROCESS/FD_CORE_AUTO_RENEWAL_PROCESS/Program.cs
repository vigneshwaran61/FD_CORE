using DataAccessLayer;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;


var builder = WebApplication.CreateBuilder(args);
var config = new ConfigurationBuilder()
           .AddJsonFile("appsettings.json").Build();
string[] domains = Convert.ToString(config.GetSection("AppSettings").GetSection("AllowedCorsDomain").Value).Split(',');

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });


//shiv added this line for json maxlength
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();
builder.Services.AddCors(options =>
{
    options.AddPolicy("MyAllowAllHeadersPolicy",
     builder =>
     {
         builder.WithOrigins(domains);
     });
});

builder.Services.AddResponseCompression(options =>
{
    options.Providers.Add<GzipCompressionProvider>();
    options.EnableForHttps = true;
});



builder.Services.AddMvc(options =>
{
    //options.Filters.Add(typeof(AuthorizationFilter));
    //options.Filters.Add(typeof(ExceptionFilter));
    options.EnableEndpointRouting = false;
});
builder.Services.AddTransient<IFD_CORE_AUTO_RENEWAL_PROCESS, FD_CORE_AUTO_RENEWAL_PROCESS_DAL>(serviceProvider => {
    return new FD_CORE_AUTO_RENEWAL_PROCESS_DAL();
});

//VAPT POINT HSTS Not Implemented
if (config.GetSection("AppSettings").GetSection("Envoirnment").Value != "Development")
{
    builder.Services.AddHsts(options =>
    {
        options.Preload = true;
        options.IncludeSubDomains = true;
        options.MaxAge = TimeSpan.FromDays(60);
    });
    builder.Services.Configure<CookiePolicyOptions>(options =>
    {
        options.MinimumSameSitePolicy = SameSiteMode.Strict;
        options.HttpOnly = HttpOnlyPolicy.None;
        options.Secure = CookieSecurePolicy.Always;
    });
    builder.Services.Configure<MvcOptions>(options =>
    {
        options.Filters.Add(new RequireHttpsAttribute());
    });
}
var app = builder.Build();

// Configure the HTTP request pipeline.
if (config.GetSection("AppSettings").GetSection("Envoirnment").Value != "Development") //(!app.Environment.IsDevelopment())
{
    app.UseCors();
    app.UseHsts();
    app.UseHttpsRedirection();
    app.UseExceptionHandler("/Home/Error");
    app.UseCookiePolicy();
}
app.UseStaticFiles();
app.UseSession();
app.UseMvc(route =>
{
    route.MapRoute(
        name: "default",
        template: "{controller=Home}/{action=Index}/{id?}");
});
//app.UseRouting();
//app.UseAuthorization();
//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();






