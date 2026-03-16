using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto
{
    public class ChangeUserStatusDto
    {
        public int UserId { get; set; }
        public UserStatus Status { get; set; } 
    }
}
