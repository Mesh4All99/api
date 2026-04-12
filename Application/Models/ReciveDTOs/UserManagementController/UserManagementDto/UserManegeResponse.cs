using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto
{
    public class UserManegeResponse
    {

        public string ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Avatar { get; set; }
        public decimal Rating { get; set; }
        public UserStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }


    }
}
