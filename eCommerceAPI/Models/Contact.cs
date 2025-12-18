namespace eCommerceAPI.Models
{
    public class Contact
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        /*public  int SubjectId { get; set; }*/ //FK
        public required Subject Subject { get; set; } //navigation property
        public string Message { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
