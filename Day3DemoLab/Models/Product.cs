
namespace Day3DemoLab.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(500)]
        public string Description { get; set; }
        [Required]
        //1234567896532154.88
        //1234567.89
        //[Column(TypeName = "decimal(9,2)")]
        public decimal Price { get; set; }
        [MaxLength(255)]
        public string? photo { get; set; }
        //Foreign key for Category
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        // Navigation property for related category
        public virtual Category Category { get; set; }
    }
}
