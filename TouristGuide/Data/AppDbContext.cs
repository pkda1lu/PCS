using Microsoft.EntityFrameworkCore;
using TouristGuide.Models;

namespace TouristGuide.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<City> Cities => Set<City>();
    public DbSet<Attraction> Attractions => Set<Attraction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attraction>()
            .HasOne(a => a.City)
            .WithMany(c => c.Attractions)
            .HasForeignKey(a => a.CityId)
            .OnDelete(DeleteBehavior.Cascade);

        // Начальные данные.
        modelBuilder.Entity<City>().HasData(
            new City
            {
                Id = 1, Name = "Москва", Region = "Центральный федеральный округ",
                Population = 13_100_000,
                History = "Москва впервые упоминается в летописи в 1147 году. " +
                          "Столица России, крупнейший политический, экономический и культурный центр страны.",
                PhotoUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/Moscow_July_2011-16.jpg?width=900",
                CoatOfArmsUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/Coat_of_Arms_of_Moscow.svg?width=200"
            },
            new City
            {
                Id = 2, Name = "Санкт-Петербург", Region = "Северо-Западный федеральный округ",
                Population = 5_600_000,
                History = "Основан Петром I в 1703 году. Бывшая столица Российской империи, " +
                          "город музеев, дворцов и каналов, объект Всемирного наследия ЮНЕСКО.",
                PhotoUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/Palace_Bridge_SPB_%28img2%29_Crop.jpg?width=900",
                CoatOfArmsUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/Coat_of_Arms_of_Saint_Petersburg_%282003%29.svg?width=200"
            },
            new City
            {
                Id = 3, Name = "Казань", Region = "Республика Татарстан",
                Population = 1_300_000,
                History = "Один из древнейших городов России, основан более 1000 лет назад. " +
                          "Столица Татарстана, где встречаются культуры Востока и Запада.",
                PhotoUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/%D0%94%D0%B2%D0%BE%D1%80%D0%B5%D1%86_%D0%B7%D0%B5%D0%BC%D0%BB%D0%B5%D0%B4%D0%B5%D0%BB%D1%8C%D1%86%D0%B5%D0%B22.jpg?width=900",
                CoatOfArmsUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/Coat_of_Arms_of_Kazan_%28Tatarstan%29.svg?width=200"
            }
        );

        modelBuilder.Entity<Attraction>().HasData(
            new Attraction
            {
                Id = 1, CityId = 1, Name = "Красная площадь",
                ShortDescription = "Главная площадь Москвы и всей страны.",
                History = "Сформировалась в конце XV века. Здесь расположены Кремль, " +
                          "собор Василия Блаженного и Мавзолей.",
                PhotoUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/Kremlin_and_Red_Square.1.jpg?width=700",
                WorkingHours = "Круглосуточно", Price = null
            },
            new Attraction
            {
                Id = 2, CityId = 1, Name = "Большой театр",
                ShortDescription = "Один из крупнейших театров оперы и балета в мире.",
                History = "Основан в 1776 году. Современное здание построено в 1856 году " +
                          "по проекту архитектора Альберта Кавоса.",
                PhotoUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/Bolshoy_Teatr.jpg?width=700",
                WorkingHours = "11:00–19:00, выходной — понедельник", Price = 2500m
            },
            new Attraction
            {
                Id = 3, CityId = 2, Name = "Государственный Эрмитаж",
                ShortDescription = "Крупнейший художественный музей России.",
                History = "Основан Екатериной II в 1764 году. Коллекция насчитывает " +
                          "более трёх миллионов произведений искусства.",
                PhotoUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/Winter_Palace_Panorama_3.jpg?width=700",
                WorkingHours = "11:00–18:00, выходной — понедельник", Price = 500m
            },
            new Attraction
            {
                Id = 4, CityId = 2, Name = "Петропавловская крепость",
                ShortDescription = "Историческое ядро Санкт-Петербурга.",
                History = "Заложена в 1703 году — дата основания города. " +
                          "Здесь находится усыпальница российских императоров.",
                PhotoUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/RUS-2016-Aerial-SPB-Peter_and_Paul_Fortress_02.jpg?width=700",
                WorkingHours = "Территория: 09:00–20:00", Price = 750m
            },
            new Attraction
            {
                Id = 5, CityId = 3, Name = "Казанский кремль",
                ShortDescription = "Объект Всемирного наследия ЮНЕСКО.",
                History = "Древнейшая часть Казани, белокаменная крепость " +
                          "с башней Сююмбике и мечетью Кул-Шариф.",
                PhotoUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/Kazan_Kremlin_-_panoramio_%286%29.jpg?width=700",
                WorkingHours = "Круглосуточно", Price = null
            },
            new Attraction
            {
                Id = 6, CityId = 3, Name = "Мечеть Кул-Шариф",
                ShortDescription = "Главная мечеть Татарстана.",
                History = "Воссоздана в 2005 году в память о мечети, разрушенной " +
                          "при взятии Казани в 1552 году.",
                PhotoUrl = "https://commons.wikimedia.org/wiki/Special:FilePath/Kazan_Kremlin_Qolsharif_Mosque_08-2016_img2.jpg?width=700",
                WorkingHours = "09:00–19:30", Price = null
            }
        );
    }
}
