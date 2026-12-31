using System.Resources;

namespace LibraryERP.Application.Resources;

/// <summary>
/// Exposes the <see cref="ResourceManager"/> for the shared validation resource file so that
/// DataAnnotations attributes can use <c>ErrorMessageResourceType</c> /
/// <c>ErrorMessageResourceName</c> for localized validation messages.
/// </summary>
public static class ValidationMessages
{
    private static readonly ResourceManager _resourceManager =
        new ResourceManager("LibraryERP.Application.Resources.Validation", typeof(ValidationMessages).Assembly);

    public static ResourceManager ResourceManager => _resourceManager;

    public static string TitleRequired => _resourceManager.GetString(nameof(TitleRequired))!;
    public static string AuthorRequired => _resourceManager.GetString(nameof(AuthorRequired))!;
    public static string IsbnRequired => _resourceManager.GetString(nameof(IsbnRequired))!;
    public static string CategoryRequired => _resourceManager.GetString(nameof(CategoryRequired))!;
    public static string TotalQuantityRange => _resourceManager.GetString(nameof(TotalQuantityRange))!;
}
