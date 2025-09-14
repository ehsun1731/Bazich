using BGame.RestApi.Config.BaseAPI.Attributes;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace BGame.RestApi.Config.BaseAPI;

internal class RouteSuffixConvention : IApplicationModelConvention
{
    public void Apply(ApplicationModel application)
    {
        foreach (var controller in application.Controllers)
        {
            var hasNoSuffixAttr = controller.Attributes
                .OfType<NoRouteSuffixAttribute>()
                .Any();

            if (!hasNoSuffixAttr) 
            {
                foreach (var selector in controller.Selectors)
                {
                    if (selector.AttributeRouteModel != null)
                        selector.AttributeRouteModel.Template += "s";
                }
            }
        }
    }
}