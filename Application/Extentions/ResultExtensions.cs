using Ardalis.Result;
using Microsoft.AspNetCore.Mvc;

namespace Application_Layer.Extentions
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResultController<T>(this Result<T> result, ControllerBase controller)
        {
            return result.Status switch
            {
                ResultStatus.Ok => controller.Ok(result.Value),

                ResultStatus.Invalid => controller.BadRequest(new
                {
                    errors = result.ValidationErrors
                }),

                ResultStatus.NotFound => controller.NotFound(new
                {
                    message = result.Errors.FirstOrDefault()
                }),

                ResultStatus.Forbidden => controller.StatusCode(403, new
                {
                    message = result.Errors.FirstOrDefault()
                }),

                ResultStatus.Unauthorized => controller.StatusCode(401, new
                {
                    message = result.Errors.FirstOrDefault()
                }),

                _ => controller.StatusCode(500)
            };
        }
    }
}