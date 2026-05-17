using Domain_Layer.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Numerics;

namespace Application_Layer.Services.AnalyticsAndDashboards
{
    public class OwnerDashboardService : IOwnerDashboardService
    {

        private readonly ApplicationDbContext _context;
        private readonly ILogger<OwnerDashboardService> _logger;
        public OwnerDashboardService(ApplicationDbContext context, ILogger<OwnerDashboardService> logger)
        {
            _context = context;
            _logger = logger;
        }



        public async Task<string> SaveFileAsync(IFormFile file)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(folderPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return "/uploads/" + fileName;
        }




        public async Task<Result<StatesOwnerDto>> StatusPlace()
        {
            var totalPlace = await _context.Places.CountAsync();
            var totalRate = await _context.Reviews.CountAsync();

            var averageRate = totalRate == 0
                ? 0
                : await _context.Reviews.AverageAsync(r => r.RateValue);

            var placeStates = await _context.Places
                .GroupBy(p => p.State)
                .Select(g => new
                {
                    State = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            var Rejected = placeStates
                .FirstOrDefault(x => x.State == PlaceStatus.Rejected)?.Count ?? 0;

            var Pending = placeStates
                .FirstOrDefault(x => x.State == PlaceStatus.Pending)?.Count ?? 0;

            var active = placeStates
                .FirstOrDefault(x => x.State == PlaceStatus.Active)?.Count ?? 0;

            var dto = new StatesOwnerDto
            {
                totalPlase = totalPlace,
                totalReate = totalRate,
                AvergReate = averageRate,
                RejectedPlase = Rejected,
                PendingPlase = Pending,
                ActivePlase = active
            };

            return Result<StatesOwnerDto>.Success(dto, "تم جلب احصائيات");
        }





        public async Task<Result<DetailsPlaceOwnerDto>> DetailsPlaceAsync(int id)
        {
            var place = await _context.Places
                .Include(p => p.Images).Include(p => p.Rates).ThenInclude(r => r.User).Include(x=>x.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PlaceId == id);

            if (place == null)
                return Result<DetailsPlaceOwnerDto>.NotFound("المكان غير موجود");

            var totalRates = place.Rates.Count();
            var average = totalRates == 0
                                      ? 0
                                      : place.Rates.Average(x => x.RateValue);

            var dto = new DetailsPlaceOwnerDto
            {
                PLaceName = place.PlaceName,
                Status = place.State.ToString(),
                Imges = place.Images.Select(i => i.ImageUrl).ToList(),
                PlaceId = id,
                Rating = place.Rates.Select(x => new RatingDto
                {
                    TotalReviews = totalRates,
                    Average = average,
                    Distribution = new RatingDistributionDto
                    {
                        Five = place.Rates.Count(x => x.RateValue == 5),
                        Four = place.Rates.Count(x => x.RateValue == 4),
                        Three= place.Rates.Count(x => x.RateValue == 3),
                        Two =  place.Rates.Count(x => x.RateValue == 2),
                        One =  place.Rates.Count(x => x.RateValue == 1)
                    }
                }).FirstOrDefault(),

                LatestReviews = place.Rates
            .OrderByDescending(x => x.CreatedAt)
            .Take(5)
            .Select(x => new ReviewDto
            {
                UserName = x.User.UserName,
                Rate = x.RateValue,
                Comment = x.Note,
                Date = x.CreatedAt
            }).ToList()
            };




            return Result<DetailsPlaceOwnerDto>.Success(dto, "تم عرض تفاصيل المكان");
        }






        public async Task<Result<PaginatedResult<ReviewDto>>> LatestReviews(int id, int Page=1 , int PageSize  = 10)
        {



            var page = Page <= 0 ? 1 : Page;
            var pageSize = PageSize <= 0 ? 10 : PageSize;


            var place = await _context.Places
               .Include(p => p.Images).Include(p => p.Rates).ThenInclude(r => r.User).Include(x => x.User)
               .AsNoTracking()
               .FirstOrDefaultAsync(x=>x.PlaceId==id);

            var totalCount =  place.Rates.Count();

            var LatestReview =  place.Rates
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ReviewDto
            {
                UserName = x.User.UserName,
                Rate = x.RateValue,
                Comment = x.Note,
                Date = x.CreatedAt
            }).Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();



            var paginatedReview = PaginatedResult<ReviewDto>
                .Sucess(LatestReview, totalCount, page, pageSize);

            return Result<PaginatedResult<ReviewDto>>
                .Success(paginatedReview, "تم جلب البيانات بنجاح");


        }
        
        public async Task<Result<RejectedDetailsOwnerDto>> RejectedDetailsOwnerAsync(int id)
        {
            var result = await _context.Places.Include(x=>x.Request)
                .Where(p => p.PlaceId == id)
                .Select(p => new
                {
                    p.State,
                    Dto = new RejectedDetailsOwnerDto
                    {

                        RejectedMessge=p.Request.RejectionReason,

                    }
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (result == null)
                return Result<RejectedDetailsOwnerDto>.NotFound("المكان غير موجود");

            if (result.State != PlaceStatus.Rejected)
                return Result<RejectedDetailsOwnerDto>.Conflict($"لا يمكن عرض تفاصيل الرفض لأن حالة المكان هي: {result.State}");

            return Result<RejectedDetailsOwnerDto>.Success(result.Dto, "تم عرض تفاصيل رفض المكان");
        }
        
        
        public async Task<Result<PaginatedResult<ResponsePlaseOwnerDto>>> GetPlaseAllAsync(OwnerDashbordFilter filter)
        {
            var query = _context.Places
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(x =>
                    EF.Functions.Like(x.PlaceName, $"%{filter.Search}%"));
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(x => x.State == filter.Status);
            }

            var totalCount = await query.CountAsync();

            var page = filter.Page <= 0 ? 1 : filter.Page;
            var pageSize = filter.PageSize <= 0 ? 10 : filter.PageSize;

            var places = await query
                .Select(x => new ResponsePlaseOwnerDto
                {
                    id = x.PlaceId,
                    PlaceName = x.PlaceName,
                    Status = x.State,

                    AverageRate = x.Rates.Any()
                        ? x.Rates.Average(r => r.RateValue)
                        : 0,

                    RatesCount = x.Rates.Count(),

                    imgeUrl = x.Images!
                        .OrderByDescending(i => i.PlaceImageId)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault()
                })
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var paginatedPlace = PaginatedResult<ResponsePlaseOwnerDto>
                .Sucess(places, totalCount, page, pageSize);

            return Ardalis.Result.Result<PaginatedResult<ResponsePlaseOwnerDto>>
                .Success(paginatedPlace, "تم جلب البيانات بنجاح");
        }






        public async Task<Result<List<DirectorateDto>>> GetDirectorateAllAsync()
        {
            var directorates = await _context.Directorates
                .AsNoTracking()
                .Select(d => new DirectorateDto
                {
                    id = d.Id,
                    Name = d.Name,
                    Districts = d.Neighborhoods.Select(x => new DistrictDto
                    {
                        Id = x.Id,
                        Name = x.Name
                    }).ToList()
                })
                .ToListAsync();

          
            return Result.Success(directorates, "تم جلب البيانات بنجاح");
        }







        public async Task<Result<CreatePlaceOwnerDto>> CreatePlaceAsync(CreatePlaceOwnerDto dto, string userId)
        {
            try
            {
                if (dto == null)
                    return Result<CreatePlaceOwnerDto>.Error("بيانات غير صالحة");

                var user = await _context.Users
                    .Where(x => x.Role.Name == "Owner")
                    .FirstOrDefaultAsync(x => x.Id == userId);

                if (user == null)
                    return Result<CreatePlaceOwnerDto>.NotFound("المستخدم غير موجود");

                var commercial = await _context.Registerations
                    .FirstOrDefaultAsync(x => x.CrNumber == dto.CommercialRegisterNumber);

                if (commercial == null)
                {
                    var commercialImagePath = await SaveFileAsync(dto.ImagePathCommercialRegister);

                    commercial = new CommericalRegisteration
                    {
                        CrNumber = dto.CommercialRegisterNumber,
                        EntityName = dto.CompanyName,
                        ExpirationDate = DateTime.UtcNow.AddYears(3),
                        UserId = user.Id,
                        ImagePath = commercialImagePath
                    };

                    _context.Registerations.Add(commercial);
                    // لا داعي لاستدعاء SaveChangesAsync هنا، EF سيهتم بالربط
                }

                var directorateExists = await _context.Directorates.AnyAsync(x => x.Id == dto.DirectorateId);
                if (!directorateExists)
                    return Result.Error("المديرية غير موجودة");

                var districtExists = await _context.Districts.AnyAsync(x => x.Id == dto.DistrictId);
                if (!districtExists)
                    return Result.Error("المنطقة غير موجودة");

                var subCategoryExists = await _context.SubCategories.AnyAsync(x => x.SubCategoryId == dto.SubCategoryId);
                
                if (!subCategoryExists)
                    return Result.Error("التصنيف الفرعي غير موجود");

                var request = new Request
                {
                    UserId = user.Id,
                    State = RequestStates.Pending,
                    CreatedAt = DateTime.UtcNow,

                    Place = new Place
                    {
                        UserId = user.Id,
                        PlaceName = dto.PlaceName,
                        OpeningTime = dto.OpeningTime,
                        ClosingTime = dto.ClosingTime,
                        Location = new Location
                        {
                            NearestLandmark = dto.NearestLandmark,
                            Latitude = dto.Latitude,
                            Longitude = dto.Longitude,
                            DistrictId = dto.DistrictId,
                            DirectorateId = dto.DirectorateId
                        },
                        
                        State = PlaceStatus.Pending,    
                        SubCategoryId = dto.SubCategoryId,
                        Description = dto.Description,
                        CommericalRegisteration = commercial // نربط الكائن مباشرة
                    }
                };

                var MineCategoryExists = await _context.Categories.AnyAsync(x => x.CategoryId == dto.MainCategoryId);

                if (!MineCategoryExists)
                    return Result.Error("التصنيف الريسي غير موجود");

                if (dto.Images != null && dto.Images.Any())
                {
                    foreach (var image in dto.Images)
                    {
                        var path = await SaveFileAsync(image);
                        request.Place.Images.Add(new PlaceImage { ImageUrl = path });
                    }
                }

                if (dto.PhoneNumber != null && dto.PhoneNumber.Any())
                {
                    foreach (var Number in dto.PhoneNumber)
                    {
                        request.Place.Phones.Add(new PhoneNumber
                        {
                            Number = Number,
                        });
                    }
                }
                _context.Requests.Add(request);

                await _context.SaveChangesAsync();

                return Result<CreatePlaceOwnerDto>.Success(dto, "تم إنشاء المحل بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating place for user {UserId}", userId);
                return Result<CreatePlaceOwnerDto>.Error("حدث خطأ أثناء إنشاء المحل");
            }
        }



        public async Task<Result<UpdatePlaceOwnerDto>> UpdatePlaceAsync(int id, UpdatePlaceOwnerDto dto, string userId)
        {
            try
            {
                if (dto == null)
                    return Result.Error("بيانات غير صالحة");

                var place = await _context.Places
                    .Include(x => x.Phones)
                    .Include(x => x.Location)
                    .FirstOrDefaultAsync(x => x.PlaceId == id);

                if (place == null)
                    return Result.NotFound("المحل غير موجود");

                // التحقق من الملكية
                if (place.UserId != userId)
                {
                    _logger.LogWarning("User {UserId} attempted to update place {PlaceId} belonging to another user.", userId, id);
                    return Result.Error("ليس لديك صلاحية لتعديل هذا المحل");
                }

                // التحقق من السجل التجاري
                var commercial = await _context.Registerations
                    .FirstOrDefaultAsync(x => x.CrNumber == dto.CommercialRegisterNumber);

                if (commercial == null)
                    return Result.NotFound("السجل التجاري غير موجود");

                // التأكد أن السجل التجاري يخص نفس المستخدم لتجنب التلاعب
                if (commercial.UserId != userId)
                {
                    return Result.Error("السجل التجاري المزود لا ينتمي لحسابك");
                }

                var directorateExists = await _context.Directorates.AnyAsync(x => x.Id == dto.DirectorateId);
                if (!directorateExists)
                    return Result.Error("المديرية غير موجودة");

                var districtExists = await _context.Districts
                    .AnyAsync(x => x.Id == dto.DistrictId);

                if (!districtExists)
                    return Result.Error("المنطقة غير موجودة");

                var subCategoryExists = await _context.SubCategories.AnyAsync(x => x.SubCategoryId == dto.SubCategoryId);
                if (!subCategoryExists)
                    return Result.Error("التصنيف الفرعي غير موجود");

                // تحديث المعلومات الأساسية
                place.PlaceName = dto.PlaceName;
                place.Description = dto.Description;
                place.SubCategoryId = dto.SubCategoryId;
                place.CommericalRegisterationId = commercial.Id;

                // تحديث الموقع
                if (place.Location == null)
                {
                    place.Location = new Location();
                }

                place.Location.NearestLandmark = dto.NearestLandmark;
                place.Location.Latitude = dto.Latitude;
                place.Location.Longitude = dto.Longitude;
                place.Location.DistrictId = dto.DistrictId;
                place.Location.DirectorateId = dto.DirectorateId;

                // تحديث بيانات الشركة في السجل التجاري
                commercial.EntityName = dto.CompanyName;

                // تحديث أرقام الهاتف
                place.Phones.Clear();
                if (dto.PhoneNumber != null && dto.PhoneNumber.Any())
                {
                    foreach (var number in dto.PhoneNumber)
                    {
                        if (!string.IsNullOrWhiteSpace(number))
                        {
                            place.Phones.Add(new PhoneNumber
                            {
                                Number = number.Trim()
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();
                return Result.Success(dto, "تم تحديث المحل بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating place {PlaceId} for user {UserId}", id, userId);
                return Result.Error("حدث خطأ أثناء تحديث المحل");
            }
        }



        public async Task<Result<string>> DeletePlaceAsync(int id, string userId)
        {
            try
            {
                var place = await _context.Places.FindAsync(id);

                if (place == null)
                {
                    return Result<string>.NotFound("المكان غير موجود");
                }

                if (place.UserId != userId)
                {
                    _logger.LogWarning("User {UserId} unauthorized attempt to delete place {PlaceId}", userId, id);
                    return Result<string>.Error("ليس لديك صلاحية لحذف هذا المكان");
                }

                _context.Places.Remove(place);
                await _context.SaveChangesAsync();

                return Result<string>.Success("تم حذف المكان بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting place {PlaceId} for user {UserId}", id, userId);
                return Result<string>.Error("حدث خطأ أثناء حذف المكان");
            }
        }




    }
}
