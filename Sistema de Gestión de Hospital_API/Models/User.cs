using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_de_Gestión_de_Hospital_API.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }                     // Unique identifier for the user
        public string FirstName { get; set; } = string.Empty;   // User's first name
        public string LastName { get; set; } = string.Empty;    // User's last name
        public string Email { get; set; } = string.Empty;       // User's email address
        public string Password { get; set; } = string.Empty;    // User's password
        public string PhoneNumber { get; set; } = string.Empty; // User's phone number
        public int StateId { get; set; }                        // Foreign key to user state (Active/Inactive)
        [ForeignKey("StateId")]
        public State State { get; set; }
        public int UserTypeId { get; set; }
        [ForeignKey("UserTypeId")]
        public UserType UserType  {get; set;}
        public int DepartmenId { get; set; }
        [ForeignKey("DepartmenId ")]
        public Department Department { get; set; }










    }





}

