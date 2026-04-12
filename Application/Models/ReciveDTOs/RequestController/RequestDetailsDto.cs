using Application_Layer.Services.PlacesManagement;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.RequestDTOs
{
    public class RequestDetailsDto
    {
        public RequestStates State { get; set; }
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

        public CommericalRegisterationDto CommericalRegisteration { get; set; } = null!;
        public RequestForDataPlaseDto DataPlase { get; set; } = null!;
        public RequestForLocationDto LocationAndAddres { get; set; } = null!;

        public List<string>? Phones { get; set; } = new List<string>();
        public List<string>? Images { get; set; } = new List<string>();

    }


    public class RequestForDataPlaseDto
    {

        public string NamePlace {  get; set; }
        public string NameOwner {  get; set; }
        public string MineCategoryName {  get; set; }
        public string SupCategoryName {  get; set; }
        public string? Description { get; set; }
        public string? WorkHours { get; set; }


    }



    public class RequestForLocationDto
    {

        public string NameDistrict { get; set; }
        public string NameDirectorate { get; set; }
        public string NearestLandmark { get; set; } = null!;
        // خط العرض
        public double? Latitude { get; set; }
        // خط طول
        public double? Longitude { get; set; }


    }


}
