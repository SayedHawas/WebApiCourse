

namespace Day3DemoLab.Models
{
    //Interface Collection  ICollection
    [Table("TblCategories")]
    public class Category
    {
        //Data Annotations for validation and database mapping
        [Key]
        public int CategoryId { get; set; }
        //[Required]
        //[StringLength(100)]
        public string Name { get; set; }
        [StringLength(500)]
        public string Description { get; set; }
        // Navigation property for related products
        public virtual ICollection<Product>? Products { get; set; }
    }
}

//{
//"Categoryid": "1",
// "Name" : "Ahmed",
//   ...
// Products [
//
//  Categoryid : 1 
// ]
//}

//OverLoad , Override 