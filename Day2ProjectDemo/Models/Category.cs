using System.ComponentModel.DataAnnotations;

namespace Day2ProjectDemo.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        //[MaxLength(100)]
        [StringLength(100, MinimumLength = 5)]
        public string Name { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
        //Soft delete
        public bool IsDeleted { get; set; } = false; //flag

    }
}
