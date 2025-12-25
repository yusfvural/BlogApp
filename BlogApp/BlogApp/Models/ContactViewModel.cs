using System.ComponentModel.DataAnnotations;

namespace BlogApp.Models;

public class ContactViewModel
{
    [Required(ErrorMessage = "Adınız zorunludur.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta adresiniz zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesajınız zorunludur.")]
    [MinLength(10, ErrorMessage = "Mesajınız en az 10 karakter olmalıdır.")]
    public string Message { get; set; } = string.Empty;
}
