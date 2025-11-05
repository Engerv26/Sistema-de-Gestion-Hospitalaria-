using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Gestión_de_Hospital_API.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }      // Identificador único del tipo de usuario
        public string Name { get; set; } = string.Empty;  
    }
}
