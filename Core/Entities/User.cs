using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;

namespace Domain_Layer.Entities;

public class User : IdentityUser
{
    public string? DeviceToken { get; set; }
    public string? Bio { get; set; }
    public UserStatus Status { get; set; } =  UserStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? Avatar { get; set; } = "https://localhost:5000/wwwroot/images/global/default.jpg";
    // Role relation
    public string RoleId { get; set; } = null!;
    public Role Role { get; set; } = null!;
    // Request Relation
    public ICollection<Request> Requests { get; } = [];
    // Favourites Relation
    public List<Favourite> Favourites { get; set; } = new();
    // Places Relation
    public ICollection<Place> Places { get; } = [];
    // Rates Relation
    public ICollection<Rate> Rates { get; } = [];
    // Registeration Relation
    public ICollection<CommericalRegisteration> Registerations { get; } = [];
}