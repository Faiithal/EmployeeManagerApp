using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; }

        [Required]
        public string Category { get; set; }

        [Range(1, 500000)]
        public decimal Price { get; set; }
    }
}
