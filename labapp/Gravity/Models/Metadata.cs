using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace labapp.Gravity.Models;


[ModelMetadataType(typeof(BookMetadata))]
public partial class Book { }

public class BookMetadata
{
    [Display(Name = "Tytuł")]
    [Required(ErrorMessage = "Tytuł jest wymagany"), StringLength(400, MinimumLength = 2)]
    public string? Title { get; set; }

    [Display(Name = "ISBN-13"), Required(ErrorMessage = "ISBN jest wymagany"), StringLength(20)]
    public string? Isbn13 { get; set; }

    [Display(Name = "Język"), Required(ErrorMessage = "Wybierz język")]
    public int? LanguageId { get; set; }

    [Display(Name = "Liczba stron"), Range(1, 20000, ErrorMessage = "Liczba stron: 1–20000")]
    public int? NumPages { get; set; }

    [Display(Name = "Data wydania"), DataType(DataType.Date)]
    public DateOnly? PublicationDate { get; set; }

    [Display(Name = "Wydawca")]
    public int? PublisherId { get; set; }
}

[ModelMetadataType(typeof(AuthorMetadata))]
public partial class Author { }

public class AuthorMetadata
{
    [Display(Name = "Autor")]
    [Required(ErrorMessage = "Nazwa autora jest wymagana"), StringLength(400, MinimumLength = 2)]
    public string? AuthorName { get; set; }
}

[ModelMetadataType(typeof(PublisherMetadata))]
public partial class Publisher { }

public class PublisherMetadata
{
    [Display(Name = "Wydawca")]
    [Required(ErrorMessage = "Nazwa wydawcy jest wymagana"), StringLength(400, MinimumLength = 2)]
    public string? PublisherName { get; set; }
}

[ModelMetadataType(typeof(BookLanguageMetadata))]
public partial class BookLanguage { }

public class BookLanguageMetadata
{
    [Display(Name = "Kod języka")]
    [Required(ErrorMessage = "Kod jest wymagany"), StringLength(20)]
    public string? LanguageCode { get; set; }

    [Display(Name = "Język")]
    [Required(ErrorMessage = "Nazwa języka jest wymagana"), StringLength(100)]
    public string? LanguageName { get; set; }
}
