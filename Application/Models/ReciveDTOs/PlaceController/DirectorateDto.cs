using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.PlaceController
{
    public class DirectorateDto
    {
        public int id {  get; set; }
        public string Name { get; set; } = null!;

        public List<DistrictDto> Districts { get; set; }= new List<DistrictDto>();

    }
}
