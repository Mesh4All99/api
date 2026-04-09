using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard;
using Ardalis.Result;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;
using System.Net;

namespace Application_Layer.Services.Impl
{
    public class OwnerDashboardService : IOwnerDashboardService
    {

        private readonly ApplicationDbContext _context;
        public OwnerDashboardService(ApplicationDbContext context)
        {
            _context = context;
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




        public async Task<Ardalis.Result.Result<StatesOwnerDto>> StatusPlace()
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

            var suspended = placeStates
                .FirstOrDefault(x => x.State == PlaceStatus.Suspended)?.Count ?? 0;

            var banned = placeStates
                .FirstOrDefault(x => x.State == PlaceStatus.Banned)?.Count ?? 0;

            var active = placeStates
                .FirstOrDefault(x => x.State == PlaceStatus.Active)?.Count ?? 0;

            var dto = new StatesOwnerDto
            {
                totalPlase = totalPlace,
                totalReate = totalRate,
                AvergReate = averageRate,
                SuspendedPlase = suspended,
                BannedPlase = banned,
                ActivePlase = active
            };

            return Ardalis.Result.Result<StatesOwnerDto>.Success(dto, "تم جلب احصائيات");
        }


        public async Task<Ardalis.Result.Result<DetailsPlaceOwnerDto>> DetailsPlaceAsync(int id)
        {
            var place = await _context.Places
                .Include(p => p.Images).Include(p => p.Rates).Include(x=>x.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PlaceId == id);

            if (place == null)
                return Ardalis.Result.Result<DetailsPlaceOwnerDto>.NotFound("المكان غير موجود");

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




            return Ardalis.Result.Result<DetailsPlaceOwnerDto>.Success(dto, "تم عرض تفاصيل المكان");
        }

        public async Task<Ardalis.Result.Result<PaginatedResult<ResponsePlaseOwnerDto>>> GetPlaseAllAsync(OwnerDashbordFilter filter)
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
                    PlaceName = x.PlaceName,
                    Status = x.State,

                    AverageRate = x.Rates.Any()
                        ? x.Rates.Average(r => r.RateValue)
                        : 0,

                    RatesCount = x.Rates.Count(),

                    imgeUrl = x.Images!
                        .OrderBy(i => i.PlaceImageId)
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


        public async Task<Ardalis.Result.Result<CreatePlaceOwnerDto>> CreatePlaceAsync(CreatePlaceOwnerDto dto)
        {
            try
            {
                if (dto == null)
                    return Ardalis.Result.Result<CreatePlaceOwnerDto>.Error( "بيانات غير صالحة");

                var user = await _context.Users.Where(x => x.Role.Name == "Owner").FirstOrDefaultAsync(x => x.Id == "01d17e48-fd2a-4e0a-9615-d9425bfaca35");
                if (user == null)
                    return Ardalis.Result.Result<CreatePlaceOwnerDto>.NotFound( "المستخدم غير موجود");

                var commercial = await _context.Registerations.FirstOrDefaultAsync(x => x.CrNumber == dto.CommercialRegisterNumber);

                if (commercial == null)
                {
                    commercial = new CommericalRegisteration
                    {
                        CrNumber = dto.CommercialRegisterNumber,
                        EntityName = dto.CompanyName,
                        ExpirationDate = DateTime.UtcNow.AddYears(3),
                        UserId = user.Id,
                        User = user,
                        ImagePath = dto.ImagePathCommercialRegister.ToString()
                    };



                    _context.Registerations.Add(commercial);
                    await _context.SaveChangesAsync();
                }
                

                var request = _context.Requests.Select(x => new Domain_Layer.Entities.Request
                {
                    UserId = user.Id,
                    // هنا مفروض مايتم تمرير الاوبجيكت كامل عشان مايصير ريفرينس لووب من الجيسون،
                    // المفروض يتم تمرير الـUserId فقط وهو موجود بالفعل.
                    User = user,
                    State = RequestStates.Pending,
                    CreatedAt = DateTime.UtcNow,
                    Place = new Place
                    {
                        UserId = user.Id,
                        // نفس الكلام هنا.
                        User = user,
                        PlaceName = dto.PlaceName,
                        //StreetName = dto.StreetName,
                        //City = dto.EnCity,
                        //Address = dto.Address,
                        //NearestLandmark = dto.NearestLandmark,
                        //Latitude = dto.Latitude,
                        //Longitude = dto.Longitude,
                        //CategoryId = dto.MainCategoryId,
                        SubCategoryId = dto.SubCategoryId,
                        Description = dto.Description,
                        //OpeningTime = dto.OpeningTime, => timeOnly Object
                        //ClosingTime = dto.ClosingTime, => timeOnly object
                        //WorkingHours = $"{dto.OpeningTime} - {dto.ClosingTime}",
                        CommericalRegisterationId = commercial.Id,
                        //Type = dto.Type,
                    }
                }).FirstOrDefault();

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

                return Ardalis.Result.Result<CreatePlaceOwnerDto>.Success(dto, "تم إنشاء المحل بنجاح");
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message;
                Console.WriteLine(inner);
                return Ardalis.Result.Result<CreatePlaceOwnerDto>.Error( "حدث خطأ أثناء إنشاء المحل");
            }
        }




        public async Task<Ardalis.Result.Result<UpdatePlaceOwnerDto>> UpdatePlaceAsync(int id, UpdatePlaceOwnerDto dto)
        {
            if (dto == null)
                return Ardalis.Result.Result<UpdatePlaceOwnerDto>
                    .Error( "بيانات غير صالحة");

            var findPlace = await _context.Places
                    .Include(d => d.Phones)
                .FirstOrDefaultAsync(x => x.PlaceId == id);

            if (findPlace == null)
                return Ardalis.Result.Result<UpdatePlaceOwnerDto>
                    .NotFound("المحل غير موجود");

            var commercial = await _context.Registerations
                .FirstOrDefaultAsync(x => x.CrNumber == dto.CommercialRegisterNumber);

            if (commercial == null)
                return Ardalis.Result.Result<UpdatePlaceOwnerDto>
                    .NotFound( "السجل التجاري غير موجود");

            findPlace.PlaceName = dto.PlaceName;
            //findPlace.Address = dto.Address;
            //findPlace.Longitude = dto.Longitude;
            findPlace.SubCategory.Category!.CategoryId = dto.MainCategoryId;
            findPlace.Description = dto.Description;
            //findPlace.City = dto.EnCity;
            //findPlace.ClosingTime = dto.ClosingTime; // => TimeOnly object
            findPlace.SubCategoryId = dto.SubCategoryId;
            //findPlace.Latitude = dto.Latitude;
            //findPlace.StreetName = dto.StreetName;
            //findPlace.NearestLandmark = dto.NearestLandmark;
            //findPlace.OpeningTime = dto.OpeningTime; => TimeOnly Object

            commercial.CrNumber = dto.CommercialRegisterNumber;
            commercial.EntityName = dto.CompanyName;

            findPlace.Phones.Clear();

            if (dto.PhoneNumber != null && dto.PhoneNumber.Any())
            {
                foreach (var number in dto.PhoneNumber)
                {
                    findPlace.Phones.Add(new PhoneNumber
                    {
                        Number = number.Trim()
                    });
                }
            }

            await _context.SaveChangesAsync();

            return Ardalis.Result.Result<UpdatePlaceOwnerDto>
                .Success(dto, "تم تحديث المحل بنجاح");
        }




        public async Task<Ardalis.Result.Result<string>> DeletePlaceAsync(int id)
        {
            var place = await _context.Places.FindAsync(id);

            if (place == null)
            {
                return Ardalis.Result.Result<string>.NotFound( "المكان غير موجود");
            }

            _context.Places.Remove(place);
            await _context.SaveChangesAsync();

            return Ardalis.Result.Result<string>.Success("تم حذف المكان بنجاح");
        }




    }
}
