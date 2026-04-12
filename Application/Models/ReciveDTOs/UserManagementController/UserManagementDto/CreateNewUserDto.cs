using Ardalis.Result;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static Application_Layer.Helper.Routing;

namespace Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto
{
    public class CreateNewUserDto
    {


        [Required(ErrorMessage = "عفواً، اسم المستخدم مطلوب")]
        public string Username { get; set; } = null!;
        [EmailAddress(ErrorMessage = "عفواً، البريد الألكتروني مطلوب")]
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "يرجى ادخال كلمة المرور، هذا الحقل لا يمكن ان يكون فارغاً.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "حقل كلمة المرور و حقل تأكيد كلمة المرور لايتطابقان يرجى ادخال نفس كلمة المرور.")]
        public string ConfirmPassword { get; set; } = null!;
        public UserType UserType { get; set; }







        //public User ToEntity(CreateNewUserDto Dto)
        //{

          
        //    return new User
        //    {
        //        UserName = Dto.Username,
        //        Email = Dto.Email,
        //        PhoneNumber = Dto.Phone,
        //        PasswordHash = Dto.Password,
                
        //        //Role = Dto.UserType.ToString(),
        //        CreatedAt = DateTime.UtcNow,
        //        Status = UserStatus.Active
        //    };
        //}

    }
}
