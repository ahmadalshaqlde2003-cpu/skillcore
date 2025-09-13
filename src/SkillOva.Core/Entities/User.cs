using Microsoft.AspNetCore.Identity;
using SkillOva.Core.Entities;

namespace SkillOva.Core.Domain
{
    public class User : IdentityUser
    {
        public string FullName { get; set; } = "";
        public string Major { get; set; } = "";
        public string PhoneNumberAlt { get; set; } = "";
        public string Country { get; set; } = "";
        public string Role { get; set; } = "Student";
        public bool IsActive { get; set; } = true;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
