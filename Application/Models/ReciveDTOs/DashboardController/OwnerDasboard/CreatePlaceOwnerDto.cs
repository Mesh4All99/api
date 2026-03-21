using Domain_Layer.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard
{
    public class CreatePlaceOwnerDto
    {
        // Basic Info
        public string PlaceName { get; set; } = null!;
        public string CommercialRegisterNumber { get; set; } = null!;
        public string CompanyName { get; set; } = null!;

        // Location
        public string StreetName { get; set; } = null!;
        //public City EnCity { get; set; }
        public string Address { get; set; }
        public string? NearestLandmark { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        // Categories
        public int MainCategoryId { get; set; }
        public int SubCategoryId { get; set; }

        // Details
        public string? Description { get; set; }
        public string Type { get; set; } 

        public TimeSpan? OpeningTime { get; set; }
        public TimeSpan? ClosingTime { get; set; }

        public List<DayOfWeek>? WorkingDays { get; set; }

        // Contact
        public List<string> PhoneNumber { get; set; } = null!;

        // Images
        public IFormFile ImagePathCommercialRegister { get; set; }
        public List<IFormFile>? Images { get; set; }


    }
}
