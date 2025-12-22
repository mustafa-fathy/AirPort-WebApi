using Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities.Auth
{
    public class AppUser : IdentityUser
    {
        public AppUser()
        {
            
        }
        public string FirstName { get; set; }
        public UserType UserType { get; set; }
        public string LastName { get; set; }
        public string ProfilePicture { get; set; }
        public int code { get; set; }
        public string CreatedById { get; set; }
        public DateTime CreationDate { get; set; }
        public string? ModifiedById { get; set; }
        public DateTime? ModificationDate { get; set; }
        public bool Deleted { get; set; }
        public bool Active { get; set; }
        public DateTime LastLogin { get; set; }
        public int? CountryId { get; set; }
        public virtual Country Country { get; set; }
        public virtual ICollection<Employee> Employees { get; set; }
        public virtual ICollection<Company> Companies { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }
        public virtual ICollection<Balance> Balances { get; set; }
        public virtual ICollection<TripRegistration> TripRegistrations { get; set; }

    }
}
