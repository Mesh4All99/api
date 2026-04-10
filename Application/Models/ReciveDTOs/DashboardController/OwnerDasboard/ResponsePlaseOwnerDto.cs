using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard
{
    public class ResponsePlaseOwnerDto
    {
        public string PlaceName { get; set; }
        public PlaceStatus Status { get; set; }
        public double AverageRate { get; set; }
        public int RatesCount { get; set; }
        public string? imgeUrl { get; set; }




    }
}
