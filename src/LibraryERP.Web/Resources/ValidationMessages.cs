using System.Resources;

namespace LibraryERP.Web.Resources;

/// <summary>
/// Exposes the <see cref="ResourceManager"/> for the shared validation resource file so that
/// DataAnnotations attributes can use <c>ErrorMessageResourceType</c> /
/// <c>ErrorMessageResourceName</c> for localized validation messages.
/// </summary>
public static class ValidationMessages
{
    private static readonly ResourceManager _resourceManager =
        new ResourceManager("LibraryERP.Web.Resources.Validation", typeof(ValidationMessages).Assembly);

    public static ResourceManager ResourceManager => _resourceManager;
}
