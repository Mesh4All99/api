using FluentValidation;

namespace Application_Layer.Validators;

public class PasswordResetDtoValidator : AbstractValidator<PasswordResetDto>
{
    public PasswordResetDtoValidator()
    {
    RuleFor(x => x.Password).NotNull().NotEmpty().WithMessage("الرجاء ادخال كلمة السر الجديدة")
        .MaximumLength(100).WithMessage("كلمة المرور لا يمكن أن تتجاوز 100 حرفاً");


    RuleFor(x => x.ConfirmPassword).NotNull().NotEmpty().WithMessage("الرجاء ادخل تأكيد كلمة السر الجديدة")
        .MaximumLength(100).WithMessage("تأكيد كلمة المرور لا يمكن أن يتجاوز 100 حرفاً")
        .Matches(x => x.Password).WithMessage("كلمة المرور وتأكيد كلمة المرور لا يتطابقان.");
    
    
    RuleFor(x => x.Email).EmailAddress().WithMessage("الرجاء إدخال بريد إلكتروني صحيح")
        .MaximumLength(100).WithMessage("البريد الإلكتروني لا يمكن أن يتجاوز 100 حرفاً");

    RuleFor(x => x.Token).NotEmpty().NotNull().WithMessage("الرجاء إدخال التوكين");

    }
}