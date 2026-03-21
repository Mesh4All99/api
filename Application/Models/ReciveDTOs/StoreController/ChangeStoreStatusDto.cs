using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.StoreDTOs
{
    public class ChangeStoreStatusDto
    {
        public int Id { get; set; }
        public PlaceStatus Status { get; set; }
    }
}
