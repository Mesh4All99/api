using Domain_Layer.Entities;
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

       //public Location Location { get; set; } = null!;
       public string DirectorateName { get; set; } = null!;
        //// Location
        public string NearestLandmark { get; set; } = null!;
        // خط العرض
        public double Latitude { get; set; }
        // خط طول

        public double Longitude { get; set; }


        public int DirectorateId { get; set; }
        public int DistrictId { get; set; }


        public TimeOnly? OpeningTime { get; set; }
        public TimeOnly? ClosingTime { get; set; }



        // Categories
        public int MainCategoryId { get; set; }
        public int SubCategoryId { get; set; }

        // Details
        public string? Description { get; set; }
       // public string Type { get; set; } 

    

        //public List<DayOfWeek>? WorkingDays { get; set; }

        // Contact
        public List<string> PhoneNumber { get; set; } = null!;

        // Images
        public IFormFile ImagePathCommercialRegister { get; set; }
        public List<IFormFile>? Images { get; set; }


    }
}
