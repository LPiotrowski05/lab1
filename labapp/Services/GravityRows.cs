namespace labapp.Services;

public record PagerModel(int Page, int TotalPages, string? Search);
public record AuthorRow(int AuthorId, string? AuthorName, int BookCount);
public record PublisherRow(int PublisherId, string? PublisherName, int BookCount);
public record LanguageRow(int LanguageId, string? LanguageCode, string? LanguageName, int BookCount);
