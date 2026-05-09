using System.Security.Claims;
using Application_Layer.Services.AnalyticsAndDashboards;

namespace WebAPI.Controllers.Owner
{

    [ApiController]
    public class PlaceManagementController : ControllerBase
    {


        private readonly IOwnerDashboardService _ownerDashboardService;

        public PlaceManagementController(IOwnerDashboardService ownerDashboardService)
        {
            _ownerDashboardService = ownerDashboardService;
        }

        //[Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]

        [HttpGet(Routing.OwnerPlaces.GetAll)]
        public async Task<Result<PaginatedResult<ResponsePlaseOwnerDto>>> GetAllPlaces([FromQuery] OwnerDashbordFilter filter)
        {
            return await _ownerDashboardService.GetPlaseAllAsync(filter);

        }



        //[Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]
        [HttpGet(Routing.OwnerPlaces.GetDirectorates)]
        public  Task<Result<List<DirectorateDto>>> DirectorateGetAll()
        {
            return _ownerDashboardService.GetDirectorateAllAsync();
        }


        //[Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]

        [HttpGet(Routing.OwnerPlaces.Details)]
        public async Task<Result<DetailsPlaceOwnerDto>> DetailsPlaces(int id)
        {
            return await _ownerDashboardService.DetailsPlaceAsync(id);
        }




        //[Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]

        [HttpGet("RejectedDetails/{id:int}")]
        public async Task<Result<RejectedDetailsOwnerDto>> RejectedDetails(int id)
        {
            return await _ownerDashboardService.RejectedDetailsOwnerAsync(id);
        }


       // [Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]

        [HttpPost(Routing.OwnerPlaces.Create)]
        public async Task<Result<CreatePlaceOwnerDto>> CreatePlace([FromForm] CreatePlaceOwnerDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Result<CreatePlaceOwnerDto>.Unauthorized();

            return await _ownerDashboardService.CreatePlaceAsync(dto, userId);
        }





        //[Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]
        [HttpPut(Routing.OwnerPlaces.Update)]
        public async Task<Result<UpdatePlaceOwnerDto>> UpdatePlace(int id, [FromForm] UpdatePlaceOwnerDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Result<UpdatePlaceOwnerDto>.Unauthorized();

            return await _ownerDashboardService.UpdatePlaceAsync(id, dto, userId);
        }


        //[HttpPut(Routing.OwnerPlaces.UpdateRequset)]
        //public async Task<IActionResult> UpdateRequset(int id, [FromBody] UpdatePlaceOwnerDto dto)
        //{
        //    var result = await _ownerDashboardService.UpdatePlaceAsync(id, dto);
        //    return Response(result);
        //}

        //[Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]
        [HttpDelete(Routing.OwnerPlaces.Delete)]
        public async Task<Result<string>> DeletePlace(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Result<string>.Unauthorized();

            return await _ownerDashboardService.DeletePlaceAsync(id, userId);
        }









        //[Authorize(Roles = "Owner")]
        [TranslateResultToActionResult]
        [HttpGet(Routing.OwnerPlaces.LatestReviews)]
        public async Task<Result<PaginatedResult<ReviewDto>>> LatestReviewsAsync(int id ,int Page=1 ,int PageSize=10)
        {
            //var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //if (string.IsNullOrEmpty(userId))
            //    return Result<string>.Unauthorized();

            return await _ownerDashboardService.LatestReviews(id,Page, PageSize);
        }







    }
}
