namespace BaiTapLon.Helpers;

public static class ImageUrlHelper
{
    public const string DefaultProductImage = "/images/products/ca-phe-den.svg";

    /// <summary>
    /// Returns a browser-safe image URL and converts legacy product .jpg paths
    /// to the matching .svg asset used by this project.
    /// </summary>
    public static string ProductImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return DefaultProductImage;
        }

        var normalizedUrl = imageUrl.Trim();
        var suffixIndex = normalizedUrl.IndexOfAny(['?', '#']);
        var path = suffixIndex >= 0 ? normalizedUrl[..suffixIndex] : normalizedUrl;
        var suffix = suffixIndex >= 0 ? normalizedUrl[suffixIndex..] : string.Empty;

        if (path.StartsWith("/images/products/", StringComparison.OrdinalIgnoreCase) &&
            path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
        {
            return $"{path[..^4]}.svg{suffix}";
        }

        return normalizedUrl;
    }
}
