using System.ComponentModel.DataAnnotations;

namespace MySite.Models
{
    public class Pokemon
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Pokemon's name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Name must only contain letters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Pokemon's type is required")]
        [StringLength(20, ErrorMessage = "Type cannot be longer than 20 characters")]
        [RegularExpression(@"^[a-zA-Z/]+$", ErrorMessage = "Type must contain only letters or a '/' for dual type Pokemon")]
        public string Type { get; set; }

        [Range(1, 100, ErrorMessage = "Level must be between 1 and 100")]
        public int Level { get; set; }

        [Display(Name = "Pokedex Number")]
        [Range(1, 1025, ErrorMessage = "Pokedex Number must be between 1 and 1025")]
        public int PokedexNumber { get; set; }
    }
}
