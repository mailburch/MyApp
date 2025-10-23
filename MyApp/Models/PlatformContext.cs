using System.ComponentModel.DataAnnotations;

namespace MyApp.Models
{
    public class Platform
    {
        [Key]
        public int PlatformId { get; set; }

        [Required(ErrorMessage = "Platform name is required.")]
        [StringLength(40, ErrorMessage = "Name cannot exceed {1} characters.")]
        [RegularExpression("^[a-zA-Z0-9 ]*$", ErrorMessage = "Only letters, numbers, and spaces allowed.")]
        [Display(Name = "Platform Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(40, ErrorMessage = "Manufacturer name must be 40 characters or fewer.")]
        [Display(Name = "Manufacturer Name")]
        public string Manufacturer { get; set; } = string.Empty;

        [Range(1970, 2100, ErrorMessage = "Year must be between 1970 and 2100.")]
        [Display(Name = "Release Year")]
        public int Year { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        [DataType(DataType.Currency)]   // just to demonstrate a DataType annotation, though not essential here
        [Display(Name = "User Rating")]
        public int Rating { get; set; }
    }
}
