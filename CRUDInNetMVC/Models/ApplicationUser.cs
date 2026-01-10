using Microsoft.AspNetCore.Identity;

namespace CRUDInNetMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public enum GenderType
        {
            Male,
            Female
        }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public GenderType Gender { get; set; }
    }
}
