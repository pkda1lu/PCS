using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TouristGuide.Models;

/// <summary>Город туристического путеводителя.</summary>
public class City
{
    public int Id { get; set; }

    [Required, Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Регион")]
    public string Region { get; set; } = string.Empty;

    [Display(Name = "Население")]
    public int Population { get; set; }

    [Display(Name = "История")]
    public string History { get; set; } = string.Empty;

    /// <summary>URL или путь к фотографии города.</summary>
    [Display(Name = "Фотография")]
    public string PhotoUrl { get; set; } = string.Empty;

    /// <summary>URL или путь к изображению герба.</summary>
    [Display(Name = "Герб")]
    public string CoatOfArmsUrl { get; set; } = string.Empty;

    /// <summary>Достопримечательности города.</summary>
    public List<Attraction> Attractions { get; set; } = new();
}
