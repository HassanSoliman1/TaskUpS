using System.ComponentModel.DataAnnotations;

namespace TASK_UPSK.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        
        public int CustomerId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount {  get; set; }

       // public ICollection<Product> Products { get; set; } = new List<Product>();

    }

}
