using Microsoft.Extensions.Options;
using WebApi.Cloths.Context;
using WebApi.Cloths.Interface.Gcloths;
using WebApi.Cloths.Interface;
using WebApi.Cloths.Mappings;
using WebApi.Cloths.Services.Gcloths;
using WebApi.Cloths.Services;
using WebApi.Cloths.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();
builder.Services.AddControllers();

builder.Services.AddDbContext<Dbasecontext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
// Add services to the container.
// Add services to the container.
builder.Services.AddTransient<IGcloths, GclothServices>();
builder.Services.AddTransient<ICloths, ClothServices>();
builder.Services.AddTransient<IUser, UserServices>();
builder.Services.AddAutoMapper(typeof(ModelsMapper));

#region Version
builder.Services.AddApiVersioning(c =>
{
    c.DefaultApiVersion = new ApiVersion(1, 0);
    c.AssumeDefaultVersionWhenUnspecified = true;
    c.ReportApiVersions = true;

});

builder.Services.AddVersionedApiExplorer(c => { c.GroupNameFormat = "'v'VVVV"; });

#endregion
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();





//services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo { Title = "WebApi.Cloth", Version = "v1" });
//    var path1 = Path.Combine(AppContext.BaseDirectory, "WebApi.Cloth.xml");
//    c.IncludeXmlComments(path1);

//});




builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
builder.Services.AddSwaggerGen();


#region jwt
//1
//Configuration["JwtSetting:key"]


var jwtsettingsection = builder.Configuration.GetSection("JwtSetting");
builder.Services.Configure<JwtSetting>(jwtsettingsection);
var jwtsetting = jwtsettingsection.Get<JwtSetting>();

builder.Services.AddAuthentication(c =>
{
    c.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    c.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    c.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(c =>
{
    c.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {

        ValidIssuer = jwtsetting.issuer,
        ValidateIssuer = true,
        ValidAudience = jwtsetting.adiunce,
        ValidateAudience = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtsetting.key)),
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true

    };

});

#endregion

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {

        var provide = app.Services.CreateScope().ServiceProvider.GetRequiredService<IApiVersionDescriptionProvider>();
        foreach (var item in provide.ApiVersionDescriptions)
        {
            c.SwaggerEndpoint($"/swagger/{item.GroupName}/swagger.json", $"WebApi.Cloth {item.GroupName}");

        }
        //c.RoutePrefix = "";
    });

    //app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebApi.Cloth v1");}) ;
}

app.UseHttpsRedirection();

app.UseCors(x =>
x.AllowAnyOrigin().
AllowAnyHeader().
AllowAnyMethod()
);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
