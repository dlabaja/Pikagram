namespace PikagramClasslib.Services;

public class MediaUrlService(string apiBaseUrl)
{
    public string Url(string relPath)
    {
        var normalizedPath = relPath.TrimStart('/');
        return $"{apiBaseUrl}/{normalizedPath}";
    }
}