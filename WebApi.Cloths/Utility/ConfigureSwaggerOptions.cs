using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace WebApi.Cloths.Utility
{
    public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
    {
        private readonly IApiVersionDescriptionProvider _provider;
        public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider)
        {
            _provider = provider;
        }
        public void Configure(SwaggerGenOptions options)
        {
            foreach (var item in _provider.ApiVersionDescriptions)
            {
                {
                    options.SwaggerDoc(item.GroupName, new OpenApiInfo { Title = item.ApiVersion.ToString(), Version = $"v{item.ApiVersion.ToString()}" });

                }

            }

            #region popup authorize

            options.AddSecurityDefinition("Bearer",
                new OpenApiSecurityScheme
                {
                    Description = "احراز هویت",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });


            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                     new OpenApiSecurityScheme
                    {

                        Reference=new OpenApiReference
                        {
                            Type=ReferenceType.SecurityScheme,
                             Id = "Bearer"
                        },
                         Name = "Bearer",
                         In=ParameterLocation.Header
                    },
                   new List<string>()
                }

            });

            #endregion

            var path1 = Path.Combine(AppContext.BaseDirectory, "WebApi.Cloth.xml");
            options.IncludeXmlComments(path1);
        }
    }
}
