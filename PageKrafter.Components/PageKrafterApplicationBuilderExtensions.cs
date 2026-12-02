using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace PageKrafter.Components;

/// <summary>Connects the editor to the request culture.</summary>
public static class PageKrafterApplicationBuilderExtensions
{
    extension(IApplicationBuilder app)
    {
        /// <summary>
        /// Selects the request culture from the Localize cookie, then from the browser's Accept-Language header.
        /// Call it once, before the endpoints run. A second call is ignored.
        /// </summary>
        /// <returns>The same application builder.</returns>
        public IApplicationBuilder UsePageKrafter()
        {
            app.UseLocalize();
            return app;
        }
    }

    extension(IEndpointRouteBuilder endpoints)
    {
        /// <summary>Maps the culture switch used by the language menu. A second call is ignored.</summary>
        /// <returns>The same route builder.</returns>
        public IEndpointRouteBuilder MapPageKrafter()
        {
            endpoints.MapLocalizeCulture();
            return endpoints;
        }
    }
}