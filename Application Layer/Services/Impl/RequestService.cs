using Application_Layer.Helper;
using Application_Layer.Models.ReciveDTOs.RequestDTOs;
using Ardalis.Result;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;
using System.Net;

namespace Application_Layer.Services.Impl
{
    public class RequestService : IRequestService
    {

        private readonly ApplicationDbContext _context;
        public RequestService(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<Ardalis.Result.Result<PaginatedResult<RequestResponsDto>>> GetRequestOrdersAsync(RequestFilterDto filterDto)
        {

            var query = _context.Requests.Include(x=>x.Place).AsNoTracking();
            if (!string.IsNullOrEmpty(filterDto.Search))
            {

                query = query.Where(r => r.Place.PlaceName.Contains(filterDto.Search));

            }
            if (filterDto.Status.HasValue)
            {
                query = query.Where(x => x.State == filterDto.Status);
            }

            var totalCount = await query.CountAsync();
            var data = await query.OrderBy(x=>x.CreatedAt).Skip((filterDto.Page - 1) * filterDto.PageSize).Take(filterDto.PageSize).Select(x => new RequestResponsDto
            {
                States = x.State,
                CreatedAt = x.CreatedAt,
                ImagePlaceUrl = x.Place.Images.Select(x => x.ImageUrl).FirstOrDefault(),
                PlaceName = x.Place.PlaceName,
                TypeRequest = x.State.ToString()

            }).ToListAsync();

            var paginated = PaginatedResult<RequestResponsDto>.Sucess(data, totalCount, filterDto.Page, filterDto.PageSize);

            return Ardalis.Result.Result<PaginatedResult<RequestResponsDto>>.Success(paginated);

        }

        public async Task<Ardalis.Result.Result<RequestAcceptOrderDto>> AcceptOrderAsync(int orderId)
        {
            var Find = await _context.Requests.FindAsync(orderId);
            if (Find != null)
            {
                if (Find.State == RequestStates.Accepted || Find.State == RequestStates.Rejected)
                    return Ardalis.Result.Result<RequestAcceptOrderDto>.Conflict( "Order already processed");

                Find.State = RequestStates.Accepted;

                await _context.SaveChangesAsync();
                return Ardalis.Result.Result<RequestAcceptOrderDto>.Success(new RequestAcceptOrderDto
                {
                    OrderId = Find.RequestId

                }, "Order accepted successfully");
            }
            return Ardalis.Result.Result<RequestAcceptOrderDto>.NotFound( "Order not found");


        }

        public async Task<Ardalis.Result.Result<RequestRejectOrderDto>> RejectOrderAsync(int orderId, string Reason)
        {
            var Find = await _context.Requests.FindAsync(orderId);
            if (Find != null)
            {
                Find.State = RequestStates.Rejected;
                Find.RejectionReason = Reason;
                await _context.SaveChangesAsync();
                return Ardalis.Result.Result<RequestRejectOrderDto>.Success(new RequestRejectOrderDto
                {
                    OrderId = Find.RequestId,
                    Reason = Find.RejectionReason

                }, "Order Reject successfully");
            }

            return Ardalis.Result.Result<RequestRejectOrderDto>.NotFound("Order not found");


        }






        //public async Task<Result<RequestDetailsDto>> RequestDetails(int RequestID)
        //{
        //    var FindToRequest=await _context.Requests.FindAsync(RequestID);
        //    if (FindToRequest != null)
        //    {
        //        var DtoRequest = new RequestDetailsDto
        //        {
                    
        //        };
        //    }


        //}











    }
}
