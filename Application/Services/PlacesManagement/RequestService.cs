using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.RequestDTOs;
using Application_Layer.Services.PlacesManagement;
using Ardalis.Result;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;
using System.Net;

namespace Application_Layer.Services
{
    public class RequestService : IRequestService
    {

        private readonly ApplicationDbContext _context;
        public RequestService(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<Result<PaginatedResult<RequestResponsDto>>> GetRequestOrdersAsync(RequestFilterDto filterDto)
        {

            var query = _context.Requests.Include(x=>x.Place).Include(x=>x.User).AsNoTracking();
            if (!string.IsNullOrEmpty(filterDto.Search))
            {

                query = query.Where(r => r.Place.PlaceName.Contains(filterDto.Search) || r.User.UserName.Contains(filterDto.Search));

            }
            if (filterDto.Status.HasValue)
            {
                query = query.Where(x => x.State == filterDto.Status);
            }

            var totalCount = await query.CountAsync();
            var data = await query.OrderByDescending(x=>x.CreatedAt).Skip((filterDto.Page - 1) * filterDto.PageSize).Take(filterDto.PageSize).Select(x => new RequestResponsDto
            {
                States = x.State,
                CreatedAt = x.CreatedAt,
                ImagePlaceUrl = x.Place.Images.Select(x => x.ImageUrl).FirstOrDefault(),
                OwnerName=x.User.UserName,
                PlaceName = x.Place.PlaceName,
                TypeRequest = x.State.ToString()

            }).ToListAsync();

            var paginated = PaginatedResult<RequestResponsDto>.Sucess(data, totalCount, filterDto.Page, filterDto.PageSize);

            return Result<PaginatedResult<RequestResponsDto>>.Success(paginated);

        }

        public async Task<Result<RequestAcceptOrderDto>> AcceptOrderAsync(int orderId)
        {
            var Find = await _context.Requests.FindAsync(orderId);
            if (Find != null)
            {
                if (Find.State == RequestStates.Accepted || Find.State == RequestStates.Rejected)
                    return Result<RequestAcceptOrderDto>.Conflict( "Order already processed");

                Find.State = RequestStates.Accepted;

                await _context.SaveChangesAsync();
                return Result<RequestAcceptOrderDto>.Success(new RequestAcceptOrderDto
                {
                    OrderId = Find.RequestId

                }, "Order accepted successfully");
            }
            return Result<RequestAcceptOrderDto>.NotFound( "Order not found");


        }
        public async Task<Result<RequestRejectOrderDto>> RejectOrderAsync(int orderId, string reason)
        {
            var request = await _context.Requests.FindAsync(orderId);
            if (request == null)
            {
                return Result<RequestRejectOrderDto>.NotFound("Order not found");
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                return Result<RequestRejectOrderDto>.Error("ÌÃ» –ﬂ— ”»» «·—›÷");
            }

            request.State = RequestStates.Rejected;
            request.RejectionReason = reason;

            await _context.SaveChangesAsync();

            return Result<RequestRejectOrderDto>.Success(new RequestRejectOrderDto
            {
                OrderId = request.RequestId,
                Reason = request.RejectionReason
            }, "Order Rejected successfully");
        }







        public async Task<Result<RequestDetailsDto>> RequestDetails(int RequestID)
        {
            var dto = await _context.Requests
                .Where(x => x.RequestId == RequestID)
                .Select(x => new RequestDetailsDto
                {
                    State = x.State,
                    CreatedAt = x.CreatedAt,

                    DataPlase = new RequestForDataPlaseDto
                    {
                        NamePlace = x.Place.PlaceName,
                        Description = x.Place.Description,
                        MineCategoryName = x.Place.SubCategory.Category.CategoryName,
                        SupCategoryName = x.Place.SubCategory.Name,
                        NameOwner = x.User.UserName,
                        WorkHours=x.Place.OpeningTime+" to "+ x.Place.ClosingTime,
                    },

                    CommericalRegisteration = x.Place.CommericalRegisteration == null ? null : new CommericalRegisterationDto
                    {
                        NameCommericalRegisteration = x.Place.CommericalRegisteration.EntityName,
                        CrNumber = x.Place.CommericalRegisteration.CrNumber,
                        ImgeUrl = x.Place.CommericalRegisteration.ImagePath
                    },

                    LocationAndAddres = new RequestForLocationDto
                    {
                        NearestLandmark = x.Place.Location.NearestLandmark,
                        Latitude = x.Place.Location.Latitude,
                        Longitude = x.Place.Location.Longitude,
                        NameDirectorate = x.Place.Location.Directorate.Name,
                        NameDistrict = x.Place.Location.District.Name
                    },

                    Phones = x.Place.Phones.Select(p => p.Number).ToList(),

                    Images = x.Place.Images.Select(i => i.ImageUrl).ToList()
                })
                .FirstOrDefaultAsync();

            if (dto == null)
                return Result<RequestDetailsDto>.NotFound("Request not found");

            return Result<RequestDetailsDto>.Success(dto, "Request Details");
        }












    }
}
