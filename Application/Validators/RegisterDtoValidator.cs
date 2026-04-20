using FluentValidation;

namespace Application_Layer.Validators;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        // username validation
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage("عفواً، اسم المستخدم مطلوب")
            
            .MaximumLength(50)
            .WithMessage("اسم المستخدم لا يمكن أن يتجاوز 50 حرفاً");
        
        // email validator
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("البريد الإلكتروني مطلوب")

            .MaximumLength(100).WithMessage("البريد الإلكتروني مطلوب")
            .MinimumLength(7).WithMessage("لا يوجد ايميل صحيح اقل من 7 احرف")
            .EmailAddress().WithMessage("الرجاء إدخال بريد إلكتروني صحيح");
        
        // password
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("يرجى ادخال كلمة المرور، هذا الحقل لا يمكن ان يكون فارغاً.")
            .MinimumLength(8).WithMessage("كلمة المرور لا يمكن ان تقل عن 8 احرف")
            .MaximumLength(100).WithMessage("كلمة المرور لا يمكن أن تتجاوز 100 حرفاً")
            .Matches("[A-Z]").WithMessage("يجب على الاقل ان يحتوي").WithMessage("يجب أن تحتوي كلمة المرور على حرف إنجليزي كبير واحد على الأقل ('A'-'Z').")
            .Matches("[a-z]").WithMessage("يجب أن تحتوي كلمة المرور على حرف إنجليزي صغير واحد على الأقل ('a'-'z').")
            .Matches("[0-9]").WithMessage("يجب أن تحتوي كلمة المرور على رقم واحد على الأقل (0-9).")
            .Matches("[^a-zA-Z0-9]").WithMessage("يجب ان تحتوي كلمة المرور على رمز واحد على الاقل");
        
        //Confirm Password
        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password)
            .WithMessage("حقل كلمة المرور و حقل تأكيد كلمة المرور لايتطابقان يرجى ادخال نفس كلمة المرور.");
        
        // usertype validation 
        RuleFor(x => x.UserType).IsInEnum().WithMessage("نوع المستخدم المختار غير موجود في النظام");
        // DeviceToken
        RuleFor(x => x.DeviceToken).NotEmpty().WithMessage("لا يمكن ان يكون توكن جهاز الاندرويد فارغاً.");
    }
}