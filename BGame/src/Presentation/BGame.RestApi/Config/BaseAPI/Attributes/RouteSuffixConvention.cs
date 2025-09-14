using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace BGame.RestApi.Config.BaseAPI.Attributes;

internal class RouteSuffixConvention : IApplicationModelConvention
{
public void Apply(ApplicationModel application)
{
    foreach (var controller in application.Controllers)
    {
        var attr = controller.Attributes
            .OfType<AddRouteSuffixAttribute>()
            .FirstOrDefault();

        if (attr != null && attr.AddSuffix)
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