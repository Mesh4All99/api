using FluentValidation;

namespace Application_Layer.Validators;

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        // email validation
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("الرجاء إدخال بريد إلكتروني صحيح.")
            .MaximumLength(100).WithMessage("البريد الإلكتروني لا يمكن أن يتجاوز 100 حرفاً");
        
        // password validation
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("يرجى ادخال كلمة المرور، هذا الحقل لا يمكن ان يكون فارغاً.");
    }
}