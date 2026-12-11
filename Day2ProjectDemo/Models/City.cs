using System.ComponentModel.DataAnnotations;

namespace Day2ProjectDemo.Models
{
    public class City
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
    }
}
