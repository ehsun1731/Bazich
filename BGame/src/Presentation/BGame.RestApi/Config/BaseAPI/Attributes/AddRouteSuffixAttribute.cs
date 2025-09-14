namespace BGame.RestApi.Config.BaseAPI.Attributes;

public class AddRouteSuffixAttribute : Attribute
{
    public bool AddSuffix { get; }

    public AddRouteSuffixAttribute(bool addSuffix = true)
    {
        AddSuffix = addSuffix;
    }
}