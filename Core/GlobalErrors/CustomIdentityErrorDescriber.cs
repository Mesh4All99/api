namespace Domain_Layer.GlobalErrors;
public class CustomIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email)
    {
        return new IdentityError
        {
            Code = nameof(DuplicateEmail),
            Description =
                "البريد الألكتروني الذي اخترته مستخدم بالفعل! قم بإختيار بريد إلكتروني اخر او قم بتسجيل الدخول"
        };
    }

    public override IdentityError InvalidEmail(string? email)
    {
        return new IdentityError
        {
            Code = nameof(InvalidEmail),
            Description = "لايمكنك إستخدام هذا البريد، الرجاء قد بإدخال بريد إلكتروني صحيح"
        };
    }

    public override IdentityError DuplicateUserName(string userName)
    {
        return new IdentityError
        {
            Code = nameof(DuplicateUserName),
            Description = "اسم المستخدم الذي اخترته مستخدم بالفعل! قم بإختيار اسم مستخدم اخر او قم بتسجيل الدخول"
        };
    }

    public override IdentityError InvalidUserName(string? userName)
    {
        return new IdentityError
        {
            Code = nameof(InvalidUserName),
            Description = "لايمكنك اختيار اسم المستخدم هذا لإحتوائه على رموز غير صالحة او نصوص غير صالحة للأستخدام"
        };
    }

    public override IdentityError InvalidToken()
    {
        return new IdentityError
        {
            Code = nameof(InvalidToken),
            Description = "التوكين غير صحيحة او لم تعد صالحة للأستعمال"
        };
    }
}