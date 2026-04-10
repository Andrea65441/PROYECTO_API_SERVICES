using API_SERVICES.Mapper;
using System.Web.Http;

namespace API_SERVICES
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
            //Inicializar AutoMapper
            AutoMapperConfig.Register();
        }
    }
}
