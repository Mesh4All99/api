using Domain_Layer.Enums;
using Microsoft.AspNetCore.Identity;

namespace Domain_Layer.Entities;

public class User : IdentityUser
{
    public string? DeviceToken { get; set; }
    public string? Bio { get; set; }
    public UserStatus Status { get; set; } =  UserStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }

    public string? Avatar { get; set; }
    // Role relation
    public string RoleId { get; set; } = null!;
    public Role Role { get; set; } = null!;
    // Request Relation
    public ICollection<Request> Requests { get;set; } = new List<Request>();
    // Favourites Relation
    public ICollection<Favourite> Favourites { get; set; } = new List<Favourite>();
    // Places Relation
    public ICollection<Place> Places { get;set; } = new List<Place>(); 
    // Rates Relation
    public ICollection<Review> Rates { get;set; } = new List<Review>(); 
    // Registeration Relation
    public ICollection<CommericalRegisteration> Registerations { get; set; } = new List<CommericalRegisteration>();
    // ReviewReaction Relation
    public ICollection<ReviewReaction> ReviewReactions { get; set; } = new List<ReviewReaction>();
}