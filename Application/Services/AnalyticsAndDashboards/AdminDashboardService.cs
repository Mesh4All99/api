
namespace Application_Layer.Services.AnalyticsAndDashboards
{
    public class AdminDashboardService : IAdminDashboardService
    {

        private readonly ApplicationDbContext _context;

        public AdminDashboardService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<Result<StatesDto>> OverviewStates()
        {
            var NewOrders = await _context.Requests.Where(x => x.State == RequestStates.Pending).CountAsync();
            var TotalPlases = await _context.Places.CountAsync();
            var TotalUsers = await _context.Users.CountAsync();
            var States = new StatesDto
            {
                NewOrders = NewOrders,
                TotalPlases = TotalPlases,
                TotalUsers = TotalUsers

            };
            if (States != null)
            {
                return Result<StatesDto>.Success(States, "�� ��� ���������� �����");

            }
            else
            {
                return Result<StatesDto>.NotFound("�� ���� ������");

            }

        }

        public async Task<Result<List<LastOrderDto>>> LastRequest()
        {
            var lastOrders = await _context.Requests
                .Include(x => x.Place)
                .ThenInclude(x => x.Images)
                .OrderByDescending(x => x.CreatedAt)
                .Take(4)
                .Select(x => new LastOrderDto
                {
                    Id = x.RequestId,
                    CreatedAt = x.CreatedAt,
                    ImgUrl = x.Place.Images.Select(i => i.ImageUrl).FirstOrDefault(),
                    NamePlace = x.Place.PlaceName,
                    State = x.State
                })
                .ToListAsync();

            if (lastOrders.Any())
            {
                return Result<List<LastOrderDto>>.Success(lastOrders, "�� ��� ��� 4 ����� �����");
            }
            else
            {
                return Result<List<LastOrderDto>>.NotFound("لا يوجد بيانات");
            }
        }
















    }
}
