using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Lab5.WebApi.Attributes;

[AttributeUsage(AttributeTargets.Parameter)]
public sealed class GuidFromHeaderAttribute : ModelBinderAttribute
{
    public GuidFromHeaderAttribute(string name)
    {
        Name = name;
        BindingSource = BindingSource.Header;
    }
}