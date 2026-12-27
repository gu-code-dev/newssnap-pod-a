namespace NewsSnap.Application.Feed;

public static class FeedLimits
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;
    public const int MaxQueryLength = 100;
    public const int MaxCategoryLength = 100;
    public const string DefaultLanguage = "en";
    public const string LanguagePattern = "^[a-zA-Z]{2,3}$";
}