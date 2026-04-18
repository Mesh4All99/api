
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
            if (!await roleManager.RoleExistsAsync(role.Name!))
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
                if (context.Categories.Any(x => x.CategoryName == placeName)) { continue; }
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
            ["ãáÇÚÈ ßÑÉ ŞÏã", "ÕÇáÇÊ ÑíÇÖíÉ (Gym)", "ãÓÇÈÍ", "ãÑÇßÒ İäæä ŞÊÇáíÉ", "ãÖÇãíÑ ÌÑí"],

            ["ÔÑßÇÊ ÊŞäíÉ", "Èäæß æãÕÇÑİ", "ãÕÇäÚ", "ÔÑßÇÊ ÇÓÊÔÇÑÇÊ", "ãßÇÊÈ ÅÏÇÑíÉ"],

            ["ÍÏÇÆŞ ÚÇãÉ", "ÍÏÇÆŞ äÈÇÊíÉ", "ÔæÇØÆ", "ãÓÇÑÇÊ ãÔí ÌÈáíÉ", "ßæÑäíÔ"],

            ["ãÓÇÌÏ", "ßäÇÆÓ", "ãÚÇÈÏ", "ãÕáíÇÊ", "ãŞÇÈÑ"],

            ["ÈáÏíÇÊ", "ãÑÇßÒ ÔÑØÉ", "ãÑÇßÒ ÏİÇÚ ãÏäí", "ãßÇÊÈ ÈÑíÏ", "ãßÊÈÇÊ ÚÇãÉ"],

            ["ãØÇÑÇÊ", "ãÍØÇÊ ÍÇİáÇÊ", "ãÍØÇÊ ŞØÇÑÇÊ", "ãßÇÊÈ ÊÃÌíÑ ÓíÇÑÇÊ", "æßÇáÇÊ ÓİÑ"],

            ["ãÏÇÑÓ", "ÌÇãÚÇÊ", "ãÑÇßÒ ÊÏÑíÈ", "ÑíÇÖ ÃØİÇá", "ãÚÇåÏ áÛÇÊ"],

            ["ÏæÑ ÓíäãÇ", "ãÚÇÑÖ İäíÉ", "ãÏä ãáÇåí", "ãÓÇÑÍ", "ãÊÇÍİ"],

            ["ãÛÇÓá ÓíÇÑÇÊ", "ãÛÇÓá ãáÇÈÓ", "ÕÇáæäÇÊ ÍáÇŞÉ", "ÕÇáæäÇÊ ÊÌãíá", "æÑÔ ÕíÇäÉ"],

            ["ãæáÇÊ ÊÌÇÑíÉ", "ÓæÈÑ ãÇÑßÊ", "ãÍáÇÊ ãáÇÈÓ", "ãÍáÇÊ ÅáßÊÑæäíÇÊ", "ÕíÏáíÇÊ"],

            ["ãÓÊÔİíÇÊ", "ÚíÇÏÇÊ", "ÚíÇÏÇÊ ÃÓäÇä", "ãÎÊÈÑÇÊ ØÈíÉ", "ãÑÇßÒ ÚáÇÌ ØÈíÚí"],

            ["İäÇÏŞ", "ÔŞŞ İäÏŞíÉ", "ãäÊÌÚÇÊ", "äõÒá", "ãæÊíáÇÊ"],

            ["ãØÇÚã æÌÈÇÊ ÓÑíÚÉ", "ãØÇÚã ÚÇÆáíÉ", "ßÇİíåÇÊ", "ãÎÇÈÒ", "ãØÇÚã ÔÚÈíÉ"]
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
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ÇáÑíÇÖÉ æÇááíÇŞÉ")!
                                    .Single().CategoryId,
                                Category =
                                    context.Categories.Where(x => x.CategoryName == "ÇáÑíÇÖÉ æÇááíÇŞÉ")!.Single(),
                            });
                            break;
                        case 1:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ÔÑßÇÊ æãÄÓÓÇÊ")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "ÔÑßÇÊ æãÄÓÓÇÊ")!.Single(),
                            });
                            break;
                        case 2:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ÍÏÇÆŞ æÃãÇßä ãİÊæÍÉ")!
                                    .Single().CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "ÍÏÇÆŞ æÃãÇßä ãİÊæÍÉ")!
                                    .Single(),
                            });
                            break;
                        case 3: //
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ãÓÇÌÏ æÏæÑ ÚÈÇÏÉ")!
                                    .Single().CategoryId,
                                Category =
                                    context.Categories.Where(x => x.CategoryName == "ãÓÇÌÏ æÏæÑ ÚÈÇÏÉ")!.Single(),
                            });
                            break;
                        case 4:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ãÑÇİŞ ÍßæãíÉ æÚÇãÉ")!
                                    .Single().CategoryId,
                                Category =
                                    context.Categories.Where(x => x.CategoryName == "ãÑÇİŞ ÍßæãíÉ æÚÇãÉ")!.Single(),
                            });
                            break;
                        case 5:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "äŞá æÓİÑ")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "äŞá æÓİÑ")!.Single(),
                            });
                            break;
                        case 6:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ÊÚáíã")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "ÊÚáíã")!.Single(),
                            });
                            break;
                        case 7:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ÊÑİíå æİäæä")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "ÊÑİíå æİäæä")!.Single(),
                            });
                            break;
                        case 8:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ÎÏãÇÊ ÚÇãÉ")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "ÎÏãÇÊ ÚÇãÉ")!.Single(),
                            });
                            break;
                        case 9:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ÊÓæŞ æÊÌÒÆÉ")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "ÊÓæŞ æÊÌÒÆÉ")!.Single(),
                            });
                            break;
                        case 10:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ÎÏãÇÊ ØÈíÉ æÕÍíÉ")!
                                    .Single().CategoryId,
                                Category =
                                    context.Categories.Where(x => x.CategoryName == "ÎÏãÇÊ ØÈíÉ æÕÍíÉ")!.Single(),
                            });
                            break;
                        case 11:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "İäÇÏŞ æÅŞÇãÉ")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "İäÇÏŞ æÅŞÇãÉ")!.Single(),
                            });
                            break;
                        case 12:
                            context.SubCategories.Add(new SubCategory()
                            {
                                Name = categoriesWithSubcategories[i][j],
                                CategoryId = context.Categories.Where(x => x.CategoryName == "ãØÇÚã æßÇİíåÇÊ")!.Single()
                                    .CategoryId,
                                Category = context.Categories.Where(x => x.CategoryName == "ãØÇÚã æßÇİíåÇÊ")!.Single(),
                            });
                            break;
                    }
                }
            }
        }

    }
}
