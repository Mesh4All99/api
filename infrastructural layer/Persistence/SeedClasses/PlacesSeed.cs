using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;
using System.Numerics;

namespace Persistence_Layer.Persistence.SeedClasses;

public static class PlacesSeed
{
    //public static async Task SeedDatabaseAsync(ApplicationDbContext context, UserManager<User> userManager)
    //{
    //    if(!context.Places.Any() && !context.Requests.Any() && !context.Places.Any())
    //    {
    //        var cities = Enum.GetValues(typeof(City)).Cast<City>().ToList();
    //        var categories = new[]
    //        {
    //            "مطعم", "كافيه", "صيدلية", "سوبر ماركت", "محل جوالات", "معرض سيارات", "مخبز هدي", "حلويات", "ورشة صيانة",
    //            "فندق"
    //        };
    //        var shopNames = new[]
    //            { "الأحقاف", "حضرموت", "الخير", "الساحل", "المنارة", "الغناء", "شبام", "النور", "الريان", "الوفاء" };

    //        var rnd = new Random();
    //        var owner = userManager.Users.Where(x => x.Role.Name!.ToLower() == "user");
    //        var user = userManager.Users.Where(x => x.Role.Name!.ToLower() == "owner");
    //        var subcategories = context.SubCategories.ToList();

    //        var request = new Request()
    //        {
    //            CreatedAt = DateTime.UtcNow.AddHours(-1),
    //            State = RequestStates.Accepted,
    //            UserId = owner.First().Id,
    //        };
    //        var details = new Places()
    //        {
    //            PlaceName = "بيتزا هاوس",
    //            Description = "مطعم لتقديم مختلف انواع البيتزا في المكلا",
    //            Address = "المكلا، فوه المساكن",
    //            City = City.Mukalla,
    //            Email = "qwerty@gmail.com",
    //            Type = context.SubCategories.OrderBy(x => x.SubCategoryId).Last().Name,
    //            SubCategoryId = 13,
    //            WorkingHours = "8 صباحا حتى 10 مساءً",
    //            Request = request,
    //            CommericalRegisteration = new CommericalRegisteration()
    //            {
    //                CrNumber = "a11b011wecc56t",
    //                EntityName = "بيتزا هاوس",
    //                ExpirationDate = DateTime.UtcNow.AddYears(5).AddDays(45),
    //                ImagePath = "",
    //                User = owner.First(),
    //                UserId = owner.First().Id,
    //            },
    //            Images = new List<PlaceImage>()
    //            {
    //                new()
    //                {
    //                    ImageUrl = "https://localhost:5001/images/places/Pizza'sHouse/unnamed.png",
    //                },
    //                new()
    //                {
    //                    ImageUrl = "https://localhost:5001/images/places/Pizza'sHouse/pizza.png",
    //                }
    //            },
    //            Phones = { new PhoneNumber() { Number = "730733409" } },
    //        };

    //        var newPlace = new Places()
    //        {
    //            CreatedAt = DateTime.UtcNow.AddYears(-5).AddMonths(-5).AddDays(-27),
    //            Rates =
    //            {
    //                new Rate()
    //                {
    //                    CreatedAt = DateTime.UtcNow.AddHours(-1), User = user.First()!, UserId = user.First().Id,
    //                    Note = "المكان رائع ويستحق الزيارة المتكررة.", RateValue = 5
    //                }
    //            },
    //            UserId = user.First().Id,
    //            Request = request
    //        };
    //        context.Places.Add(newPlace);

    //        for (int i = 1; i <= 50; i++)
    //        {
    //            var currentCity = cities[i % cities.Count];
    //            var categoryName = categories[i % categories.Length];
    //            var shopName = $"{categoryName} {shopNames[i % shopNames.Length]} {i}";

    //            var newRequest = new Request()
    //            {
    //                CreatedAt = DateTime.UtcNow,
    //                UserId = owner.ElementAt(i % owner.Count()).Id,
    //                State = RequestStates.Accepted
    //            };
    //            var newDetails = new Places()
    //            {
    //                PlaceName = shopName,
    //                Description = $"{categoryName} متميز في محافظة حضرموت، مديرية {currentCity}.",
    //                Address = $"{currentCity} - الشارع العام",
    //                City = currentCity,
    //                Type = categories[i % categories.Length],
    //                WorkingHours = "8:00 AM - 10:00 PM",
    //                SubCategoryId = i,
    //                Request = newRequest, // الربط هنا يحل مشكلة الـ Foreign Key

    //                CommericalRegisteration = new CommericalRegisteration()
    //                {
    //                    CrNumber = $"CR-HADR-{4000 + i}",
    //                    EntityName = shopName,
    //                    ExpirationDate = DateTime.UtcNow.AddYears(2),
    //                    ImagePath = "",
    //                    UserId = owner.ElementAt(i % owner.Count()).Id,
    //                },
    //                Email = $"contact{i}@hadr-biz.com",
    //                Images = new List<PlaceImage>()
    //                {
    //                    new() { ImageUrl = $"/images/places/place_{i}.png" }
    //                },
    //                Phones = new List<PhoneNumber>()
    //                {
    //                    new PhoneNumber() { Number = "730" + (300000 + i) }
    //                }
    //            };

    //            var place = new Places()
    //            {
    //                CreatedAt = DateTime.UtcNow,
    //                UserId = owner.ElementAt(i % owner.Count()).Id,
    //                State = PlaceStatus.Active,
    //                Request = newRequest,
    //                Rates =
    //                {
    //                    new Rate()
    //                    {
    //                        CreatedAt = DateTime.UtcNow,
    //                        UserId = user.ElementAt(i % user.Count()).Id,
    //                        Note = "من أفضل الأماكن في حضرموت",
    //                        RateValue = (sbyte)rnd.Next(1, 5)
    //                    }
    //                }
    //            };
    //            context.Places.Add(place);
    //        }

    //        await context.SaveChangesAsync();
    //    }
    //}




    public static async Task SeedDatabaseAsync(ApplicationDbContext context, UserManager<User> userManager)
    {
        if (!context.Places.Any())
        {
            var cities = Enum.GetValues(typeof(City)).Cast<City>().ToList();

            var categories = new[]
            {
            "مطعم","كافيه","صيدلية","سوبر ماركت","محل جوالات",
            "معرض سيارات","مخبز","حلويات","ورشة صيانة","فندق"
        };

            var shopNames = new[]
            {
            "الأحقاف","حضرموت","الخير","الساحل","المنارة",
            "الغناء","شبام","النور","الريان","الوفاء"
        };

            var rnd = new Random();

            var owners = userManager.Users
                .Where(x => x.Role.Name!.ToLower() == "owner")
                .ToList();

            var users = userManager.Users
                .Where(x => x.Role.Name!.ToLower() == "user")
                .ToList();

            var subcategories = context.SubCategories.ToList();

            for (int i = 1; i <= 50; i++)
            {
                var city = cities[i % cities.Count];
                var category = categories[i % categories.Length];
                var shopName = $"{category} {shopNames[i % shopNames.Length]} {i}";

                var owner = owners[i % owners.Count];
                var user = users[i % users.Count];

                //var request = new Request
                //{
                //    CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(1, 30)),
                //    State = RequestStates.Accepted,
                //    UserId = owner.Id
                //};



                var request = new Request
                {
                    CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(1, 30)),
                    State = RequestStates.Accepted,
                    UserId = owner.Id
                };

                context.Requests.Add(request);
                await context.SaveChangesAsync();   // مهم جداً
                var categoriesDb = context.Categories.ToList();


                var place = new Place
                {
                    CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(1, 100)),
                    PlaceName = shopName,
                    Description = $"{category} متميز في مدينة {city}",
                    WorkingHours = "8 صباحاً - 10 مساءً",

                    StreetName = "الشارع العام",
                    NearestLandmark = "بجانب المسجد الكبير",
                    CategoryId = categoriesDb[i % categoriesDb.Count].CategoryId,
                    Latitude = 14.5425 + rnd.NextDouble() / 10,
                    Longitude = 49.1242 + rnd.NextDouble() / 10,

                    OpeningTime = new TimeSpan(8, 0, 0),
                    ClosingTime = new TimeSpan(22, 0, 0),

                    City = city,
                    Type = category,

                    Address = $"{city} - الشارع العام",
                    Email = $"place{i}@example.com",

                    SubCategoryId = subcategories[i % subcategories.Count].SubCategoryId,

                    UserId = owner.Id,
                    State = PlaceStatus.Active,

                    RequestId = request.RequestId,   // الحل هنا

                    CommericalRegisteration = new CommericalRegisteration
                    {
                        CrNumber = $"CR-HAD-{4000 + i}",
                        EntityName = shopName,
                        ExpirationDate = DateTime.UtcNow.AddYears(3),
                        ImagePath = "",
                        UserId = owner.Id
                    }
                };

                context.Places.Add(place);
            }

                await context.SaveChangesAsync();
        }
    }




}