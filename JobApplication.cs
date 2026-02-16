using System.ComponentModel.DataAnnotations;
using JobTracker.Enums;

namespace JobTracker.Models

{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Company name must be between 2 and 100 characters")]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Position is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Position must be between 2 and 100 characters")]
        [Display(Name = "Position")]
        public string Position { get; set; } = string.Empty;

        [Required(ErrorMessage = "Application date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Application Date")]
        public DateTime AppliedDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Status is required")]
        [Display(Name = "Status")]
        public ApplicationStatus Status { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }
    }
}
