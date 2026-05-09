using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        public int Age { get; set; }

        public string Course { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
