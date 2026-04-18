using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.RequestDTOs
{
    public class RequestAcceptOrderDto
    {
        [Required(ErrorMessage = "معرف الطلب مطلوب")]
        public int OrderId { get; set; }
    }
}
