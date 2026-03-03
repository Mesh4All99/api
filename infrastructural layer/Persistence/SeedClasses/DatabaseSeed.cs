using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;

namespace Persistence_Layer.Persistence.SeedClasses;

public static class DatabaseSeed
{
    public static async Task SeedDatabaseAsync(ApplicationDbContext context, UserManager<User> userManager, RoleManager<Role> roleManager)
    {
        Role[] rolesToAdd =
        [
            new()
            {
                Id = Guid.NewGuid().ToString(),
                Name =  "Admin",
                NormalizedName =  "ADMIN",
            }, new()
            {
                Id = Guid.NewGuid().ToString(),
                Name =  "Owner",
                NormalizedName =  "OWNER",
            }, new()
            {
                Id =  Guid.NewGuid().ToString(),
                Name =  "User",
                NormalizedName =  "USER",
            }
        ];
        foreach (var role in rolesToAdd)
        {
            if (! await roleManager.RoleExistsAsync(role.Name!))
            {
                await roleManager.CreateAsync(role);
            }   
        }
        await context.SaveChangesAsync();

        // Categories Seed
        
        var names = new ArrayOfNames();
        if (!context.Categories.Any())
        {
            foreach (var placeName in names.Names)
            {
                if (context.Categories.Any(x => x.CategoryName == placeName)){continue;}
                var categories = new List<Category>()
                {
                    new()
                    {
                        CategoryName =  placeName
                    }
                };
                await context.Categories.AddRangeAsync(categories);
            }
            await context.SaveChangesAsync();
        }
        // sub-categories seed
        string[][] categoriesWithSubcategories = new string[][]
        {
            ["ملاعب كرة قدم", "صالات رياضية (Gym)", "مسابح", "مراكز فنون قتالية", "مضامير جري"],

            ["شركات تقنية", "بنوك ومصارف", "مصانع", "شركات استشارات", "مكاتب إدارية"],

            ["حدائق عامة", "حدائق نباتية", "شواطئ", "مسارات مشي جبلية", "كورنيش"],

            ["مساجد", "كنائس", "معابد", "مصليات", "مقابر"],

            ["بلديات", "مراكز شرطة", "مراكز دفاع مدني", "مكاتب بريد", "مكتبات عامة"],

            ["مطارات", "محطات حافلات", "محطات قطارات", "مكاتب تأجير سيارات", "وكالات سفر"],

            ["مدارس", "جامعات", "مراكز تدريب", "رياض أطفال", "معاهد لغات"],

            ["دور سينما", "معارض فنية", "مدن ملاهي", "مسارح", "متاحف"],

            ["مغاسل سيارات", "مغاسل ملابس", "صالونات حلاقة", "صالونات تجميل", "ورش صيانة"],

            ["مولات تجارية", "سوبر ماركت", "محلات ملابس", "محلات إلكترونيات", "صيدليات"],

            ["مستشفيات", "عيادات", "عيادات أسنان", "مختبرات طبية", "مراكز علاج طبيعي"],

            ["فنادق", "شقق فندقية", "منتجعات", "نُزل", "موتيلات"],

            ["مطاعم وجبات سريعة", "مطاعم عائلية", "كافيهات", "مخابز", "مطاعم شعبية"]
        };
        if (!context.SubCategories.Any())
        {
            for (int i = 0; i < categoriesWithSubcategories.Length; i++)
            {
                for (int j = 0; j < categoriesWithSubcategories[i].Length; j++)
                {
                    switch (i)
                    {
                        case 0:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "الرياضة واللياقة")!
                                    .Single().CategoryId,
                                Category =
                                    context.Categories.Where(x => x.CategoryName == "الرياضة واللياقة")!.Single(),
                            });
                            break;
                        case 1:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "شركات ومؤسسات")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "شركات ومؤسسات")!.Single(),
                            });
                            break;
                        case 2:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "حدائق وأماكن مفتوحة")!
                                    .Single().CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "حدائق وأماكن مفتوحة")!
                                    .Single(),
                            });
                            break;
                        case 3: //
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "مساجد ودور عبادة")!
                                    .Single().CategoryId,
                                Category =
                                    context.Categories.Where(x => x.CategoryName == "مساجد ودور عبادة")!.Single(),
                            });
                            break;
                        case 4:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "مرافق حكومية وعامة")!
                                    .Single().CategoryId,
                                Category =
                                    context.Categories.Where(x => x.CategoryName == "مرافق حكومية وعامة")!.Single(),
                            });
                            break;
                        case 5:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "نقل وسفر")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "نقل وسفر")!.Single(),
                            });
                            break;
                        case 6:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "تعليم")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "تعليم")!.Single(),
                            });
                            break;
                        case 7:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ترفيه وفنون")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "ترفيه وفنون")!.Single(),
                            });
                            break;
                        case 8:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "خدمات عامة")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "خدمات عامة")!.Single(),
                            });
                            break;
                        case 9:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "تسوق وتجزئة")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "تسوق وتجزئة")!.Single(),
                            });
                            break;
                        case 10:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "خدمات طبية وصحية")!
                                    .Single().CategoryId,
                                Category =
                                    context.Categories.Where(x => x.CategoryName == "خدمات طبية وصحية")!.Single(),
                            });
                            break;
                        case 11:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "فنادق وإقامة")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "فنادق وإقامة")!.Single(),
                            });
                            break;
                        case 12:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "مطاعم وكافيهات")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "مطاعم وكافيهات")!.Single(),
                            });
                            break;
                    }
                }
            }
        }

    }
}
