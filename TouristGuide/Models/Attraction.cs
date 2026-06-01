using System.ComponentModel.DataAnnotations;

namespace TouristGuide.Models;

/// <summary>Достопримечательность, относящаяся к городу.</summary>
public class Attraction
{
    public int Id { get; set; }

    [Required, Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Краткое описание")]
    public string ShortDescription { get; set; } = string.Empty;

    [Display(Name = "История")]
    public string History { get; set; } = string.Empty;

    [Display(Name = "Фотография")]
    public string PhotoUrl { get; set; } = string.Empty;

    [Display(Name = "Часы работы")]
    public string WorkingHours { get; set; } = string.Empty;

    /// <summary>Стоимость посещения; null или 0 — бесплатно.</summary>
    [Display(Name = "Стоимость посещения")]
    public decimal? Price { get; set; }

    // Связь с городом.
    public int CityId { get; set; }
    public City? City { get; set; }
}
