using System.ComponentModel.DataAnnotations;

namespace eCommerceAPI.Models
{
    public class UserDTO
    {
        public required string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        [Required]
        public string PhoneNumber { get; set; } = "";
        [EmailAddress]
        public required string EmailAddress { get; set; } = "";
        [MinLength(5, ErrorMessage = "Please enter atleast 5 characters")]
        [MaxLength(100, ErrorMessage = "MaxLenth 99 chaarectors")]
        public required string Address { get; set; } = "";
    }
}
