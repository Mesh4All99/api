namespace Application_Layer.Models.ReciveDTOs.UserManagementController.UserManagementDto
{
    public class UserManegeResponse
    {
        public string ID { get; set; } = null!;
        public string? Name { get; set; }
        public string? Email { get; set; }
        public int Rating { get; set; }
        public UserStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Avatar { get; set; }
    }
}
