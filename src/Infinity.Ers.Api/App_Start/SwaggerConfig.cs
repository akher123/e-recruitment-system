using System.Web.Http;
using WebActivatorEx;
using Infinity.Ers.Api;
using Swashbuckle.Application;
using System.IO;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace Infinity.Ers.Api
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
            .EnableSwagger(c =>
            {
                c.SingleApiVersion("v1", "BPSC API Documantation");

                string filePath = string.Format(@"{0}\bin\Infinity.Ers.Api.xml", System.AppDomain.CurrentDomain.BaseDirectory);
                c.IncludeXmlComments(filePath);

                filePath = Path.Combine(System.AppContext.BaseDirectory, @"bin\Infinity.Ers.Admin.Api.xml");
                c.IncludeXmlComments(filePath);

                c.IncludeXmlComments(string.Format(@"{0}\bin\Infinity.Ers.General.Api.xml",
                                     System.AppDomain.CurrentDomain.BaseDirectory));

                c.IncludeXmlComments(string.Format(@"{0}\bin\Infinity.Ers.Applicant.Api.xml",
                                  System.AppDomain.CurrentDomain.BaseDirectory));

            })
           .EnableSwaggerUi();
        }
    }
}
