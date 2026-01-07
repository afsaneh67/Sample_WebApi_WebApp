using Microsoft.AspNetCore.Authentication.Cookies;
using WebApp.Cloths.Interfaces;
using WebApp.Cloths.Interfaces.Generic;
using WebApp.Cloths.Services;
using WebApp.Cloths.Services.Generic;
using WebApp.Cloths.Utility;

var builder = WebApplication.CreateBuilder(args);




// Add services to the container.
builder.Services.AddCors();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
//AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

#region cooke authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(x => {
        x.Cookie.HttpOnly = true;
        x.ExpireTimeSpan = TimeSpan.FromMinutes(13);
        x.LoginPath = "/login/index";

    });

builder.Services.AddHttpContextAccessor();
#endregion

var ApiUrlAddresses = builder.Configuration.GetSection("ApiUrls");
builder.Services.Configure<ApiUrls>(ApiUrlAddresses);


//builder.Services.AddHttpClient(httpClient =>
//{
//    httpClient.DefaultRequestHeaders.ProxyAuthorization = new AuthenticationHeaderValue("Bearer", "");

//});
//builder.Services.AddHttpClient("github", c =>
//{
//    c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "");
//});

builder.Services.AddTransient<ICustomer, CustomerServices>();
builder.Services.AddTransient<IHome, HomeServices>();
builder.Services.AddTransient<IGCloths, GClothsServices>();
builder.Services.AddTransient<ICloths, ClothsServices>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();


app.UseCors(options => options.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=login}/{id?}")
    .WithStaticAssets();


app.Run();
