using Domain_Layer.Entities;
using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.DashboardDTOs.AdminDashboardController
{
    public class LastOrderDto
    {
        public string NamePlace { get; set; } =string.Empty;
        public string ImgUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
        public RequestStates State { get; set; }
       


    }
}
