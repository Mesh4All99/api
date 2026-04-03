using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.DashboardController.OwnerDasboard
{
    public class StatesOwnerDto
    {
        public int totalPlase { get; set;  }
        public int totalReate { get; set; }
        public double AvergReate { get; set; }


        public int SuspendedPlase { get; set; }
        public int BannedPlase { get; set; }
        public int ActivePlase { get; set; }



    }
}
