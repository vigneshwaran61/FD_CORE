using FD_CORE_BROKER_MASTER.Helper;
using FD_CORE_BROKER_MST_DAL;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var config = new ConfigurationBuilder()
           .AddJsonFile("appsettings.json").Build();
string[] domains = Convert.ToString(config.GetSection("AppSettings").GetSection("AllowedCorsDomain").Value).Split(',');
builder.Services.AddCors(options =>
{
    options.AddPolicy("MyAllowAllHeadersPolicy",
     builder =>
     {
         builder.WithOrigins(domains);
     });
});
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();
builder.Services.AddTransient<IBrokerMaster, BrokerMaster_Dal>(serviceProvider => {
    return new BrokerMaster_Dal();
});

builder.Services.AddMvc(options => {
    options.Filters.Add(typeof(AuthorizationFilter));
    options.Filters.Add(typeof(ExceptionFilter));
    options.EnableEndpointRouting = false;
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
if (!app.Environment.IsDevelopment())
{
    app.UseCors();
    app.UseHsts();
    app.UseHttpsRedirection();
    app.UseExceptionHandler("/Error");
    app.UseCookiePolicy();
}
app.UseStaticFiles();
app.UseSession();
app.UseMvc(routes =>
{
    routes.MapRoute(
        name: "default",
        template: "{controller=Home}/{action=Index}/{id?}");
});
//app.UseRouting();
//app.UseAuthorization();
//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
