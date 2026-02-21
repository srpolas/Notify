using Microsoft.AspNetCore.Identity;
using Notify.Domain.Enums;

namespace Notify.Domain.Entities;

public class User : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
    public virtual UserContact? ContactInfo { get; set; }
}
