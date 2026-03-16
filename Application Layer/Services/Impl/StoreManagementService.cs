using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.StoreDTOs;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;
using System.Net;

namespace Application_Layer.Services.Impl
{
    public class StoreManagementService : IStoreManagementService
    {
        private readonly ApplicationDbContext _context;
        public StoreManagementService(ApplicationDbContext context)
        {
            _context = context;
        }








        public async Task<ApiResponse<PaginatedResult<StoreResponsDto>>> GetStoreAllAsync(StoreFilterDto filterDto)
        {
            var query = _context.Places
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
                    //Category = x.Category.CategoryName.ToString(),

                    ImageUrl =
                              x.Images
                                 .OrderBy(i => i.PlaceImageId)
                                 .Select(i => i.ImageUrl)
                                 .Take(1)
                                 .FirstOrDefault(),
                    Status = x.State.ToString()
                })
                .ToListAsync();

            var pagination = PaginatedResult<StoreResponsDto>
                .Sucess(stores, totalCount, page, pageSize);

            return ApiResponse<PaginatedResult<StoreResponsDto>>
                .Success(pagination, "تم جلب بيانات المحلات");
        }


        public async Task<ApiResponse<StoreStatusTotalPlaseDto>> GetStatusTotalPlase()
        {
            var result = await _context.Places
     .AsNoTracking()
     .GroupBy(x => 1)
     .Select(g => new StoreStatusTotalPlaseDto
     {
         Total = g.Count(),
         Approved = g.Count(x => x.State == PlaceStatus.Active),
         Banned = g.Count(x => x.State == PlaceStatus.Banned),
         Suspended = g.Count(x => x.State == PlaceStatus.Suspended)
     })
     .FirstAsync();
            return ApiResponse<StoreStatusTotalPlaseDto>.Success(result, "تم جلب إجمالي عدد المحلات");


        }


        public async Task<ApiResponse<SuspendAndActivateStoreDto>> SuspendStore(int placeId)
        {
            var place = await _context.Places.FirstOrDefaultAsync(p => p.PlaceId == placeId);

            if (place == null)
            {
                return ApiResponse<SuspendAndActivateStoreDto>.Error(HttpStatusCode.NotFound, "المحل غير موجود");
            }
            if (place.State == PlaceStatus.Suspended)
            {
                return ApiResponse<SuspendAndActivateStoreDto>.Error(HttpStatusCode.BadRequest, "هذا المحل معلق بالفعل");
            }

            place.State = PlaceStatus.Suspended;
            try
            {
                await _context.SaveChangesAsync();

                return ApiResponse<SuspendAndActivateStoreDto>.Success(new SuspendAndActivateStoreDto
                {
                    PlaceID = place.PlaceId
                }, "تم تعليق المحل بنجاح");
            }
            catch (Exception ex)
            {
                return ApiResponse<SuspendAndActivateStoreDto>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء تحديث حالة المحل");
            }
        }

        public async Task<ApiResponse<SuspendAndActivateStoreDto>> ActivateStore(int placeID)
        {
            var place = await _context.Places.FirstOrDefaultAsync(p => p.PlaceId == placeID);
            if (place == null)
            {
                return ApiResponse<SuspendAndActivateStoreDto>.Error(HttpStatusCode.NotFound, "المحل غير موجود");
            }

            if (place.State == PlaceStatus.Active)
            {
                return ApiResponse<SuspendAndActivateStoreDto>.Error(HttpStatusCode.BadRequest, "المحل نشط بالفعل");
            }

            place.State = PlaceStatus.Active;

            try
            {
                await _context.SaveChangesAsync();

                return ApiResponse<SuspendAndActivateStoreDto>.Success(new SuspendAndActivateStoreDto
                {
                    PlaceID = place.PlaceId
                }, "تم تنشيط المحل بنجاح");
            }
            catch (Exception)
            {
                return ApiResponse<SuspendAndActivateStoreDto>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء محاولة التنشيط");
            }
        }


        public async Task<ApiResponse<string>> ChangeStoreStatus(int id, PlaceStatus status)
        {
            var place = await _context.Places.FindAsync(id);

            if (place == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "المحل غير موجود");

            if (place.State == status)
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "الحالة نفسها بالفعل");

            place.State = status;
            await _context.SaveChangesAsync();

            return ApiResponse<string>.Success("تم تحديث الحالة");
        }

        public async Task<ApiResponse<string>> DeleteStore(int placeID)
        {
            var place = await _context.Places.FindAsync(placeID);

            if (place == null)
            {
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "المحل غير موجود بالفعل");
            }
            try
            {
                _context.Places.Remove(place);
                await _context.SaveChangesAsync();

                return ApiResponse<string>.Success("تم حذف المحل بنجاح");
            }
            catch (Exception)
            {
                return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, "فشل حذف المحل بسبب قيود في قاعدة البيانات");
            }
        }




    }
}
