namespace WebAPI.Controllers;

[ApiController]
public class MyBaseController : ControllerBase
{
    protected IActionResult HandleResult<T>(Ardalis.Result.Result<T> result)
    {
        return result.Status switch
        {
            ResultStatus.Ok => Ok(result.Value),
            ResultStatus.Invalid => HandleValidationErrors(result), // الشكل الجميل للأخطاء المتعددة
            ResultStatus.NotFound => CustomProblem(StatusCodes.Status404NotFound, "غير موجود", result.Errors.FirstOrDefault()),
            ResultStatus.Unauthorized => CustomProblem(StatusCodes.Status401Unauthorized, "غير مصرح", result.Errors.FirstOrDefault()),
            ResultStatus.Forbidden => CustomProblem(StatusCodes.Status403Forbidden, "دخول ممنوع", result.Errors.FirstOrDefault()),
            _ => CustomProblem(StatusCodes.Status400BadRequest, "خطأ في الطلب", result.Errors.FirstOrDefault())
        };
    }
    private IActionResult CustomProblem(int statusCode, string title, string detail)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        };

        return new ObjectResult(problem)
        {
            StatusCode = statusCode
        };
    }
    private IActionResult HandleValidationErrors<T>(Result<T> result)
    {
        var errors = result.ValidationErrors
            .GroupBy(e => e.Identifier)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        return ValidationProblem(new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "فشل في التحقق من البيانات",
            Detail = "يرجى مراجعة قائمة الأخطاء المرفقة لتصحيحها."
        });
    }
}