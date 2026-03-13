using Application_Layer.Helper;
using Application_Layer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAPI.Controllers.Common;
namespace WebAPI.Controllers.Admin
{
    [Authorize(Roles = "Admin")]

    public class AdminDashboardController : AppControllerBase
    {

        private readonly ILogger<AdminDashboardController> _logger;
        private readonly IAdminDashboardService _adminDashboardService;
        public AdminDashboardController(ILogger<AdminDashboardController> logger, IAdminDashboardService adminDashboardService)
        {
            _logger = logger;
            _adminDashboardService = adminDashboardService;
        }

        [Authorize(Roles = "Admin")]

        [HttpGet(Routing.AdminDashboard.GetOrdersStatus)]
        public async Task<IActionResult> GetOverview()
        {
            return Response(await _adminDashboardService.OverviewStates());
        }

        [Authorize(Roles = "Admin")]

        [HttpGet(Routing.AdminDashboard.GetLatestOrders)]
        public async Task<IActionResult> GetLastOrder()
        {
            return Response(await _adminDashboardService.LastOrder());
        }



    }
}
