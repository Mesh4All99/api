using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.StoreDTOs
{
    public class StoreStatusTotalPlaseDto
    {

        
            public int Total { get; set; }
            public int Suspended { get; set; }
            public int Approved { get; set; }
            public int Banned { get; set; }
        

    }
}
