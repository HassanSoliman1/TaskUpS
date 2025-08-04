using System.ComponentModel.DataAnnotations;

namespace TASK_UPSK.Models
{
    public class Product
    {

        [Key]
        public int ProductId { get; set; }
        public string Name { get; set; } 
        public string Description { get; set; } 
        public decimal Price { get; set; }
        public int Stock {  get; set; }
        public int OrderId { get; set; } 
        public Order Order { get; set; } 


    }
}
