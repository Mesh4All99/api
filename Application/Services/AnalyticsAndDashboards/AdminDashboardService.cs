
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

        public async Task<Ardalis.Result.Result<RequestListResponse>> LastOrder()
        {
            var LastOrder = await _context.Requests.Include(x => x.Place).ThenInclude(x => x.Images).OrderByDescending(x => x.CreatedAt).Select(x => new LastOrderDto
            {
                CreatedAt = x.CreatedAt,
                ImgUrl = x.Place.Images.Select(x => x.ImageUrl).FirstOrDefault(),
                NamePlace = x.Place.PlaceName,
                State = x.State

            }).ToListAsync();
            var CountForRequst = LastOrder.Count();
            if (LastOrder != null)
            {
                return Result<RequestListResponse>.Success(new RequestListResponse
                {
                    LastOrders = LastOrder,
                    totalcount = CountForRequst
                }, "�� ��� ��� ��� �����");
            }
            else
            {
                return Result<RequestListResponse>.NotFound( "�� ���� ������");
            }
        }



















    }
}
