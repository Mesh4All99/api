namespace WebAPI.Controllers;

[ApiController]
public class MyBaseController : ControllerBase
{
    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return result.Value is null ? NoContent() : Ok(result.Value);
        }

        // سحب الرسالة من الـ Service
        string serviceMessage = result.Errors.FirstOrDefault() ?? "حدث خطأ غير متوقع";

        return result.Status switch
        {
            ResultStatus.NotFound => Problem(statusCode: 404, title: "Not Found", detail: serviceMessage),
            ResultStatus.Unauthorized => Problem(statusCode: 401, title: "Unauthorized", detail: serviceMessage),
            ResultStatus.Forbidden => Problem(statusCode: 403, title: "Forbidden", detail: serviceMessage),
            
            ResultStatus.Invalid => HandleValidationErrors(result), 
            
            _ => Problem(statusCode: 400, title: "Bad Request", detail: serviceMessage)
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