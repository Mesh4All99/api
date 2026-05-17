using Microsoft.AspNetCore.Hosting;
using Application_Layer.Models.ReciveDTOs.StoreController;
using Microsoft.AspNetCore.Http;
using System.IO;
using Application_Layer.Services.InfrastructureAndUtilities;

namespace Application_Layer.Services.PlacesManagement
{
    public class StoreManagementService : IStoreManagementService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IUrlProvider _urlProvider;

        public StoreManagementService(ApplicationDbContext context, IWebHostEnvironment env, IUrlProvider urlProvider)
        {
            _context = context;
            _env = env;
            _urlProvider = urlProvider;
        }



        public async Task<Result<PaginatedResult<StoreResponsDto>>> GetStoreAllAsync(StoreFilterDto filterDto)
        {
            var query = _context.Places
   .Include(x => x.User)
   .Include(x => x.SubCategory)
       .ThenInclude(sc => sc.Category)
   .Include(x => x.Images)
   .AsNoTracking();


            if (!string.IsNullOrWhiteSpace(filterDto.Search))
            {
                query = query.Where(x =>
                                 EF.Functions.Like(x.PlaceName, $"%{filterDto.Search}%"));
            }
            if (filterDto.Status.HasValue)
            {
                query = query.Where(x => x.State == filterDto.Status);
            }
            var totalCount = await query.CountAsync();



            var page = filterDto.Page <= 0 ? 1 : filterDto.Page;
            var pageSize = filterDto.PageSize <= 0 ? 10 : filterDto.PageSize;



            var stores = await query
                .OrderByDescending(x => x.PlaceId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new StoreResponsDto
                {
                    Id = x.PlaceId,
                    Name = x.PlaceName == null ? "unknow" : x.PlaceName,
                    OwnerName = x.User != null ? x.User.UserName : "",
                    Category = x.SubCategory.Category.CategoryName.ToString(),

                    ImageUrl =
                              x.Images
                                 .OrderByDescending(i => i.PlaceImageId)
                                 .Select(i => i.ImageUrl)
                                 .Take(1)
                                 .FirstOrDefault(),
                    Status = x.State == PlaceStatus.Active ? "���" :
                             x.State == PlaceStatus.Pending ? "��� ��������" :
                             x.State == PlaceStatus.Rejected ? "�����" :
         "����"
                })
                .ToListAsync();

            var pagination = PaginatedResult<StoreResponsDto>
                .Sucess(stores, totalCount, page, pageSize);

            return Result<PaginatedResult<StoreResponsDto>>
                .Success(pagination, "�� ��� ������ �������");
        }


        public async Task<Result<StoreStatusTotalPlaseDto>> GetStatusTotalPlase()
        {
            var result = await _context.Places
     .AsNoTracking()
     .GroupBy(x => 1)
     .Select(g => new StoreStatusTotalPlaseDto
     {
         Total = g.Count(),
         Active = g.Count(x => x.State == PlaceStatus.Active),
         Pending = g.Count(x => x.State == PlaceStatus.Pending),
         Rejected = g.Count(x => x.State == PlaceStatus.Rejected)
     })
     .FirstAsync();
            return Result<StoreStatusTotalPlaseDto>.Success(result, "�� ��� ������ ��� �������");


        }


        public async Task<Result<SuspendAndActivateStoreDto>> ClosedStore(int placeId)
        {
            var place = await _context.Places.FirstOrDefaultAsync(p => p.PlaceId == placeId);

            if (place == null)
            {
                return Result<SuspendAndActivateStoreDto>.NotFound("����� ��� �����");
            }
            if (place.State == PlaceStatus.Closed)
            {
                return Result<SuspendAndActivateStoreDto>.Conflict( "��� ����� ���� ������");
            }

            place.State = PlaceStatus.Closed;
            try
            {
                await _context.SaveChangesAsync();

                return Result<SuspendAndActivateStoreDto>.Success(new SuspendAndActivateStoreDto
                {
                    PlaceID = place.PlaceId
                }, "�� ������ ����� �����");
            }
            catch (Exception ex)
            {
                return Result<SuspendAndActivateStoreDto>.Error("��� ��� ����� ����� ���� �����");
            }
        }




        public async Task<Result<SuspendAndActivateStoreDto>> RejectedStore(int placeId)
        {
            var place = await _context.Places.FirstOrDefaultAsync(p => p.PlaceId == placeId);

            if (place == null)
            {
                return Result<SuspendAndActivateStoreDto>.NotFound("����� ��� �����");
            }
            if (place.State == PlaceStatus.Rejected)
            {
                return Result<SuspendAndActivateStoreDto>.Conflict("��� ����� ����� ������");
            }

            place.State = PlaceStatus.Rejected;
            try
            {
                await _context.SaveChangesAsync();

                return Result<SuspendAndActivateStoreDto>.Success(new SuspendAndActivateStoreDto
                {
                    PlaceID = place.PlaceId
                }, "�� ���� ����� �����");
            }
            catch (Exception ex)
            {
                return Result<SuspendAndActivateStoreDto>.Error("��� ��� ����� ����� ���� �����");
            }
        }




        public async Task<Result<SuspendAndActivateStoreDto>> ActivateStore(int placeID)
        {
            var place = await _context.Places.FirstOrDefaultAsync(p => p.PlaceId == placeID);
            if (place == null)
            {
                return Result<SuspendAndActivateStoreDto>.NotFound( "����� ��� �����");
            }

            if (place.State == PlaceStatus.Active)
            {
                return Result<SuspendAndActivateStoreDto>.NotFound("����� ��� ������");
            }

            place.State = PlaceStatus.Active;

            try
            {
                await _context.SaveChangesAsync();

                return Result<SuspendAndActivateStoreDto>.Success(new SuspendAndActivateStoreDto
                {
                    PlaceID = place.PlaceId
                }, "�� ����� ����� �����");
            }
            catch (Exception)
            {
                return Result<SuspendAndActivateStoreDto>.Error( "��� ��� ����� ������ �������");
            }
        }


        public async Task<Result<string>> ChangeStoreStatus(int id, PlaceStatus status)
        {
            var place = await _context.Places.FindAsync(id);

            if (place == null)
                return Result<string>.NotFound("����� ��� �����");

            if (place.State == status)
                return Result<string>.Conflict("������ ����� ������");

            place.State = status;
            await _context.SaveChangesAsync();

            return Result<string>.Success("�� ����� ������");
        }

        public async Task<Result<string>> DeleteStore(int id)
        {
            var place = await _context.Places.FindAsync(id);

            if (place == null)
            {
                return Result<string>.NotFound( "����� ��� ����� ������");
            }
            try
            {
                _context.Places.Remove(place);
                await _context.SaveChangesAsync();

                return Result<string>.Success("�� ��� ����� �����");
            }
            catch (Exception)
            {
                return Result<string>.Error("��� ��� ����� ���� ���� �� ����� ��������");
            }
        }

        public async Task<Result<EditingForStoreDto>> EditingForStore(EditingForStoreDto dto)
        {
            var place = await _context.Places.Include(x=>x.SubCategory).ThenInclude(p => p.Category)
                .Include(p => p.CommericalRegisteration)
                .Include(p => p.Location).ThenInclude(x=>x.District).ThenInclude(d=>d.Directorate)
                .Include(p => p.Images)
                .Include(p => p.Phones)
                .FirstOrDefaultAsync(p => p.PlaceId == dto.PlaceId);

            if (place == null)
            {
                return Result<EditingForStoreDto>.NotFound("المحل غير موجود");
            }

            // Update basic details
            if (!string.IsNullOrEmpty(dto.Name)) place.PlaceName = dto.Name;
            if (!string.IsNullOrEmpty(dto.Description)) place.Description = dto.Description;
            if (dto.SubCategoryId.HasValue && dto.SubCategoryId.Value != place.SubCategoryId)
            {
                var subCategoryExists = await _context.SubCategories.AnyAsync(sc => sc.SubCategoryId == dto.SubCategoryId.Value);
                if (!subCategoryExists)
                {
                    return Result<EditingForStoreDto>.Error("التصنيف الفرعي المختار غير موجود");
                }
                place.SubCategoryId = dto.SubCategoryId.Value;
            }
            if (dto.OpeningTime.HasValue) place.OpeningTime = dto.OpeningTime;
            if (dto.ClosingTime.HasValue) place.ClosingTime = dto.ClosingTime;
            place.State = dto.Status;

            // Update Location
            if (place.Location == null)
            {
                place.Location = new Domain_Layer.Entities.Location();
            }
            if (dto.DirectorateId.HasValue && dto.DirectorateId.Value != place.Location.DirectorateId)
            {
                var exists = await _context.Directorates.AnyAsync(d => d.Id == dto.DirectorateId.Value);
                if (!exists) return Result<EditingForStoreDto>.Error("المديرية المختارة غير موجودة");
                place.Location.DirectorateId = dto.DirectorateId.Value;
            }

            if (dto.DistrictId.HasValue && dto.DistrictId.Value != place.Location.DistrictId)
            {
                var exists = await _context.Districts.AnyAsync(d => d.Id == dto.DistrictId.Value);
                if (!exists) return Result<EditingForStoreDto>.Error("المنطقة المختارة غير موجودة");
                place.Location.DistrictId = dto.DistrictId.Value;
            }
            if (!string.IsNullOrEmpty(dto.NearestLandmark)) place.Location.NearestLandmark = dto.NearestLandmark;
            if (dto.Latitude.HasValue) place.Location.Latitude = dto.Latitude.Value;
            if (dto.Longitude.HasValue) place.Location.Longitude = dto.Longitude.Value;

            // Update Commercial Registration
            if (place.CommericalRegisteration == null)
            {
                place.CommericalRegisteration = new Domain_Layer.Entities.CommericalRegisteration();
            }
            if (!string.IsNullOrEmpty(dto.CommercialRegisterNumber)) place.CommericalRegisteration.CrNumber = dto.CommercialRegisterNumber;
            if (!string.IsNullOrEmpty(dto.CompanyName)) place.CommericalRegisteration.EntityName = dto.CompanyName;

            // Save CR Image
            if (dto.CommercialRegisterImage != null && dto.CommercialRegisterImage.Length > 0)
            {
                var file = dto.CommercialRegisterImage;
                var fileExtension = Path.GetExtension(file.FileName).ToLower();
                string uploadsFolder = Path.Combine(_env.WebRootPath, $"images/stores/{place.PlaceId}/cr");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                await using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
                var baseUrl = _urlProvider.GetBaseUrl();
                place.CommericalRegisteration.ImagePath = $"{baseUrl}/images/stores/{place.PlaceId}/cr/{uniqueFileName}";
            }

            // Save Additional Images
            if (dto.StoreImages != null && dto.StoreImages.Count > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, $"images/stores/{place.PlaceId}/additional");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                
                var baseUrl = _urlProvider.GetBaseUrl();
                foreach (var file in dto.StoreImages.Take(5))
                {
                    if (file.Length > 0)
                    {
                        var fileExtension = Path.GetExtension(file.FileName).ToLower();
                        string uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        await using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }
                        place.Images.Add(new Domain_Layer.Entities.PlaceImage
                        {
                            ImageUrl = $"{baseUrl}/images/stores/{place.PlaceId}/additional/{uniqueFileName}",
                            PlaceId = place.PlaceId
                        });
                    }
                }
            }

            if (dto.PhoneNumbers != null)
            {
                place.Phones.Clear();
                
                foreach (var phone in dto.PhoneNumbers)
                {
                    if (!string.IsNullOrWhiteSpace(phone))
                    {
                        place.Phones.Add(new Domain_Layer.Entities.PhoneNumber
                        {
                            Number = phone,
                            PlaceId = place.PlaceId
                        });
                    }
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Result<EditingForStoreDto>.Error("حدث خطأ أثناء تحديث بيانات المحل. يرجى التأكد من صحة البيانات.");
            }

            return Result<EditingForStoreDto>.Success(dto, "تم تحديث بيانات المحل بنجاح");
        }

        public async Task<Result<StoreDetailsForEditDto>> GetStoreForEdit(int placeId)
        {
            var place = await _context.Places
                .Include(p => p.CommericalRegisteration)
                .Include(p => p.Location)
                .Include(p => p.Images)
                .Include(p => p.SubCategory)
                .FirstOrDefaultAsync(p => p.PlaceId == placeId);

            if (place == null)
            {
                return Result<StoreDetailsForEditDto>.NotFound("المحل غير موجود");
            }

            var dto = new StoreDetailsForEditDto
            {
                PlaceId = place.PlaceId,
                Status = place.State,
                Name = place.PlaceName,
                PrimaryCategoryId = place.SubCategory?.CategoryId,
                SubCategoryId = place.SubCategoryId,
                Description = place.Description,
                OpeningTime = place.OpeningTime,
                ClosingTime = place.ClosingTime,
                
                DirectorateId = place.Location?.DirectorateId,
                DistrictId = place.Location?.DistrictId,
                NearestLandmark = place.Location?.NearestLandmark,
                Latitude = place.Location?.Latitude,
                Longitude = place.Location?.Longitude,

                CommercialRegisterNumber = place.CommericalRegisteration?.CrNumber,
                CompanyName = place.CommericalRegisteration?.EntityName,
                CommercialRegisterImageUrl = place.CommericalRegisteration?.ImagePath,

                Phones= place.Phones?.Select(p => p.Number).ToList(),
                StoreImageUrls = place.Images?.Select(i => i.ImageUrl).ToList(),
                
            };

            return Result<StoreDetailsForEditDto>.Success(dto, "تم استرجاع بيانات المحل بنجاح");
        }

    }
}

