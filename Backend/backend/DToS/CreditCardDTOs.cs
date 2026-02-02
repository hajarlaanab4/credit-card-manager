using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class CreateCreditCardDto
{
    [Required(ErrorMessage = "Le numéro de carte est requis")]
    [StringLength(16, MinimumLength = 16, ErrorMessage = "Le numéro doit contenir exactement 16 chiffres")]
    [RegularExpression(@"^\d{16}$", ErrorMessage = "Le numéro doit contenir uniquement des chiffres")]
    public string CardNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom du titulaire est requis")]
    [MaxLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
    public string CardHolderName { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date d'expiration est requise")]
    public DateTime ExpirationDate { get; set; }

    [Required(ErrorMessage = "Le type de carte est requis")]
    [MaxLength(50)]
    public string CardType { get; set; } = string.Empty;
}

public class UpdateCreditCardDto
{
    [Required(ErrorMessage = "Le nom du titulaire est requis")]
    [MaxLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
    public string CardHolderName { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date d'expiration est requise")]
    public DateTime ExpirationDate { get; set; }
}

public class CreditCardResponseDto
{
    public int Id { get; set; }
    public string MaskedCardNumber { get; set; } = string.Empty;
    public string CardHolderName { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; }
    public string CardType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
