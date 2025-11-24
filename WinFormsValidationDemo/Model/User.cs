
using System.ComponentModel.DataAnnotations;


namespace WinFormsValidationDemo.Model
{
    internal class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username wajib diisi")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username 3-50 karakter")] 
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email wajib diisi")]
        [EmailAddress(ErrorMessage = "Format email tidak valid")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password wajib diisi")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password minimal 6 karakter")] 
        public string Password { get; set; } = string.Empty;
        [Required(ErrorMessage = "Nama lengkap wajib diisi")]
        [StringLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
        public string FullName { get; set; } = string.Empty;

        [Range(10, 120, ErrorMessage = "Umur harus antara 10 dan 120")]
        public int? Age { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
