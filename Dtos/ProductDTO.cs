using System.ComponentModel.DataAnnotations;

namespace TASK_UPSK.Dtos
{
    public class ProductDTO
    {

        [Required(ErrorMessage = "Name is Required ")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is Required ")]
        public string Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
        public int OrderId { get; set; } 

    }
}
