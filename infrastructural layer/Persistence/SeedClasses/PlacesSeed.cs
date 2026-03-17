using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;

namespace Persistence_Layer.Persistence.SeedClasses;

public static class PlacesSeed
{
    public static async Task SeedDatabaseAsync(ApplicationDbContext context, UserManager<User> userManager)
    {
        if(!context.Places.Any() && !context.Requests.Any())
        {
            var cities = Enum.GetValues(typeof(City)).Cast<City>().ToList();
            var categories = new[]
            {
                "مطعم", "كافيه", "صيدلية", "سوبر ماركت", "محل جوالات", "معرض سيارات", "مخبز هدي", "حلويات", "ورشة صيانة",
                "فندق"
            };
            var shopNames = new[]
                { "الأحقاف", "حضرموت", "الخير", "الساحل", "المنارة", "الغناء", "شبام", "النور", "الريان", "الوفاء" };

            var rnd = new Random();
            var owner = userManager.Users.Where(x => x.Role.Name!.ToLower() == "user");
            var user = userManager.Users.Where(x => x.Role.Name!.ToLower() == "owner");
            var subcategories = context.SubCategories.ToList();

            var request = new Request()
            {
                CreatedAt = DateTime.UtcNow.AddHours(-1),
                State = RequestStates.Accepted,
                UserId = owner.First().Id,
            };
            var newPlace = new Place()
            {
                PlaceName = "بيتزا هاوس",
                //StreetName = "شارع الاسكان",
                Description = "مطعم لتقديم مختلف انواع البيتزا في المكلا",
                Address = "المكلا، فوه المساكن",
                //NearestLandmark = "400 كيلو متر",
                //City = City.Mukalla,
                Email = "qwerty@gmail.com",
                SubCategoryId = 62,
                //Type = "خاص",
                WorkingHours = "8 صباحا حتى 10 مساءً",
                CreatedAt = DateTime.UtcNow.AddYears(-5).AddMonths(-5).AddDays(-27),
                Request = request,
                UserId = user.First().Id,
                Rates =
                {
                    new Rate()
                    {
                        CreatedAt = DateTime.UtcNow.AddHours(-1), User = user.First()!, UserId = user.First().Id,
                        Note = "المكان رائع ويستحق الزيارة المتكررة.", RateValue = 5
                    }
                },
                CommericalRegisteration = new CommericalRegisteration()
                {
                    CrNumber = "a11b011wecc56t",
                    EntityName = "بيتزا هاوس",
                    ExpirationDate = DateTime.UtcNow.AddYears(5).AddDays(45),
                    ImagePath = "",
                    User = owner.First(),
                    UserId = owner.First().Id,
                },
                Images = new List<PlaceImage>()
                {
                    new()
                    {
                        ImageUrl = "https://localhost:5001/images/places/Pizza'sHouse/unnamed.png",
                    },
                    new()
                    {
                        ImageUrl = "https://localhost:5001/images/places/Pizza'sHouse/pizza.png",
                    }
                },
                Phones = { new PhoneNumber() { Number = "000000000" } },
            };
            context.Places.Add(newPlace);
            await context.SaveChangesAsync();
        }
    }
}