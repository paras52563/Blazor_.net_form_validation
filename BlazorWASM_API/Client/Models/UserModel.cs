namespace BlazorWASM_API.Client.Models
{
    using System.ComponentModel.DataAnnotations;

    public class UserModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(20, ErrorMessage = "Name cannot exceed 20 characters")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Range(18, 60)]
        public int Age { get; set; }
    }


}
