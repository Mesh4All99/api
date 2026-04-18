using System.ComponentModel.DataAnnotations;

namespace Application_Layer.Models.ReciveDTOs.StoreDTOs
{
    public class ChangeStoreStatusDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الحالة الجديدة مطلوبة")]
        public PlaceStatus Status { get; set; }
    }
}
