
namespace Application_Layer.Services.PlacesManagement
{
    public class StoreManagementService : IStoreManagementService
    {
        private readonly ApplicationDbContext _context;
        public StoreManagementService(ApplicationDbContext context)
        {
            _context = context;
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

        public async Task<Result<string>> DeleteStore(int placeID)
        {
            var place = await _context.Places.FindAsync(placeID);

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




    }
}
