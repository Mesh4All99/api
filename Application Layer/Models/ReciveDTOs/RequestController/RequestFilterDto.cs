using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.RequestDTOs
{
    public class RequestFilterDto
    {
        public string? Search { get; set; }

        public RequestStates? Status { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
