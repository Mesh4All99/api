using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.RequestDTOs
{
    public class RequestResponsDto
    {
        public string PlaceName { get; set; } = null!;
        public string ImagePlaceUrl { get; set; } = null!;
        public string OwnerName { get; set; } = null!;
        public DateTime CreatedAt { get; init; }
        public string TypeRequest { get; init; } = "المالك";
        public RequestStates States { get; init; } 


    }
}
