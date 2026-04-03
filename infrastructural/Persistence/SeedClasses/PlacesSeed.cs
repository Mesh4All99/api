using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;

namespace Persistence_Layer.Persistence.SeedClasses;

public static class PlacesSeed
{
    public static async Task SeedDatabaseAsync(ApplicationDbContext context, UserManager<User> userManager)
    {
        if(!context.Places.Any())
        {
            var owner = userManager.Users.Where(x => x.Role.Name!.ToLower() == "user");
            var user = userManager.Users.Where(x => x.Role.Name!.ToLower() == "owner");
            var request = new Request
            {
                CreatedAt = DateTime.UtcNow.AddHours(-1),
                State = RequestStates.Accepted,
                UserId = owner.First().Id,
            };
            var location = new Location
            {
                Latitude = 5.051651654,
                Longitude = 14.1561651,
                DirectorateId = 1,
                DistrictId = 4,
                NearestLandmark = "جامعة حضرموت المساكن",
            };
            var newPlace = new Place
            {
                PlaceName = "بيتزا هاوس",
                Description = "مطعم لتقديم مختلف انواع البيتزا في المكلا",
                OpeningTime = new TimeOnly(8,00), // يمثل 24 ساعدة من الساعة 8 صباحا وحتى 11 مساءً.
                ClosingTime = new TimeOnly(23,00),
                Email = "qwerty@gmail.com",
                CreatedAt = DateTime.UtcNow.AddYears(-5).AddMonths(-5).AddDays(-27),
                UnavailableAt = [WeekDays.الجمعة],
                Request = request,
                SubCategoryId = 62,
                UserId = owner.First().Id,
                Location = location,
                Rates =
                {
                    new Review
                    {
                        CreatedAt = DateTime.UtcNow.AddHours(-1), 
                        User = user.First(), UserId = user.First().Id,
                        Note = "المكان رائع ويستحق الزيارة المتكررة.", RateValue = 5
                    },
                    new Review
                    {
                        CreatedAt = DateTime.UtcNow.AddHours(-2), 
                        User = user.First(),
                        UserId = user.ElementAt(2).Id,
                        Note = "جيد يحتاج إلى مراعاة الاسعار و فتح فرع جديد بسبب الزحمة الزادئة", RateValue = 3
                    },
                    new Review
                    {
                        CreatedAt = DateTime.UtcNow.AddDays(-1), 
                        User = user.First(), UserId = user.ElementAt(3).Id,
                        Note = "ممتاز، ولكن ليس الافضل", RateValue = 4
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