using System.ComponentModel.DataAnnotations;

namespace dotnet_mvc_expense_tracker.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Type { get; set; } // income / expense

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public string Status { get; set; } // active / not active
    }
}