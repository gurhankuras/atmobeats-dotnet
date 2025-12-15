namespace mobil.Extensions;

public static class HttpContextAccessorExtensions
{
    public static string GetRequestLanguage(this IHttpContextAccessor httpContextAccessor, string defaultLanguage = "en")
    {
        var langHeader = httpContextAccessor.HttpContext?
            .Request.Headers["Accept-Language"].ToString();
        var lang = langHeader?
            .Split(',').FirstOrDefault()?.Split(';').FirstOrDefault()?.Split('-')?.FirstOrDefault() ?? defaultLanguage;
        if (string.IsNullOrEmpty(lang))
        {
            return defaultLanguage;
        }
        return lang;
    }
}