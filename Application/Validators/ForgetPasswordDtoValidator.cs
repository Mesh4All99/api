using FluentValidation;

namespace Application_Layer.Validators;

public class ForgetPasswordDtoValidator : AbstractValidator<ForgetPasswordDto>
{
    public ForgetPasswordDtoValidator()
    {
        RuleFor(x => x.Email).EmailAddress().WithMessage("الرجاء إدخال بريد إلكتروني صحيح")
            .MaximumLength(100).WithMessage("البريد الإلكتروني لا يمكن أن يتجاوز 100 حرفاً");
        
    }
}