using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.RequestDTOs
{
    public class RequestRejectOrderDto
    {
        public int OrderId { get; set; }
        public string? Reason { get; set; }

    }
}
