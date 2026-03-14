using System.ComponentModel.DataAnnotations.Schema;

namespace F1Tips.API.DataAccess.Model;

public class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    [ForeignKey(nameof(RoleId))]
    public Role Role { get; set; }
    public string Username { get; set; }
    [NotMapped]
    public string Password { get; set; }
    public string Hash { get; set; }
    public string Salt { get; set; }
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }

}
