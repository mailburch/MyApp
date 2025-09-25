using System.ComponentModel.DataAnnotations;

namespace MyApp.Models   // ← use your project's namespace
{
    public class Platform
    {
        public int PlatformId { get; set; }

        [Required, StringLength(40)]
        public string Name { get; set; } = "";

        [StringLength(40)]
        public string Manufacturer { get; set; } = "";

        [Range(1970, 2100)]
        public int Year { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }
    }
}
