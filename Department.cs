using System.ComponentModel.DataAnnotations;

namespace CRUD.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}