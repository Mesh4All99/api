using Domain_Layer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto
{
    public class UserFilterDto
    {
        public string? Search { get; set; }

        public UserStatus? Status { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
