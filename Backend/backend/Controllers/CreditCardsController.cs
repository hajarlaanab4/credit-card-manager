using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.DTOs;
using backend.Models;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CreditCardsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CreditCardsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CreditCardResponseDto>>> GetCards()
    {
        var userId = GetCurrentUserId();

        var cards = await _context.CreditCards
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CreditCardResponseDto
            {
                Id = c.Id,
                MaskedCardNumber = MaskCardNumber(c.CardNumber),
                CardHolderName = c.CardHolderName,
                ExpirationDate = c.ExpirationDate,
                CardType = c.CardType,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return Ok(cards);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CreditCardResponseDto>> GetCard(int id)
    {
        var userId = GetCurrentUserId();

        var card = await _context.CreditCards
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (card == null)
        {
            return NotFound(new { message = "Carte non trouvée" });
        }

        return Ok(new CreditCardResponseDto
        {
            Id = card.Id,
            MaskedCardNumber = MaskCardNumber(card.CardNumber),
            CardHolderName = card.CardHolderName,
            ExpirationDate = card.ExpirationDate,
            CardType = card.CardType,
            CreatedAt = card.CreatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<CreditCardResponseDto>> CreateCard(CreateCreditCardDto dto)
    {
        var userId = GetCurrentUserId();
        var cleanCardNumber = dto.CardNumber.Replace(" ", "").Replace("-", "");

        if (cleanCardNumber.Length != 16 || !cleanCardNumber.All(char.IsDigit))
        {
            return BadRequest(new { message = "Le numéro de carte doit contenir exactement 16 chiffres" });
        }

        if (!IsValidLuhn(cleanCardNumber))
        {
            return BadRequest(new { message = "Numéro de carte invalide (échec de la validation Luhn)" });
        }

        if (dto.ExpirationDate <= DateTime.UtcNow)
        {
            return BadRequest(new { message = "La date d'expiration doit être dans le futur" });
        }

        var cardExists = await _context.CreditCards
            .AnyAsync(c => c.CardNumber == cleanCardNumber && c.UserId == userId);

        if (cardExists)
        {
            return BadRequest(new { message = "Cette carte est déjà enregistrée" });
        }

        var card = new CreditCard
        {
            UserId = userId,
            CardNumber = cleanCardNumber,
            CardHolderName = dto.CardHolderName.ToUpper().Trim(),
            ExpirationDate = dto.ExpirationDate,
            CardType = dto.CardType,
            CreatedAt = DateTime.UtcNow
        };

        _context.CreditCards.Add(card);
        await _context.SaveChangesAsync();

        var response = new CreditCardResponseDto
        {
            Id = card.Id,
            MaskedCardNumber = MaskCardNumber(card.CardNumber),
            CardHolderName = card.CardHolderName,
            ExpirationDate = card.ExpirationDate,
            CardType = card.CardType,
            CreatedAt = card.CreatedAt
        };

        return CreatedAtAction(nameof(GetCard), new { id = card.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCard(int id, UpdateCreditCardDto dto)
    {
        var userId = GetCurrentUserId();

        var card = await _context.CreditCards
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (card == null)
        {
            return NotFound(new { message = "Carte non trouvée" });
        }

        if (dto.ExpirationDate <= DateTime.UtcNow)
        {
            return BadRequest(new { message = "La date d'expiration doit être dans le futur" });
        }

        card.CardHolderName = dto.CardHolderName.ToUpper().Trim();
        card.ExpirationDate = dto.ExpirationDate;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCard(int id)
    {
        var userId = GetCurrentUserId();

        var card = await _context.CreditCards
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (card == null)
        {
            return NotFound(new { message = "Carte non trouvée" });
        }

        _context.CreditCards.Remove(card);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? User.FindFirst(JwtRegisteredClaimNames.Sub)
                          ?? User.FindFirst("sub");

        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            throw new UnauthorizedAccessException("Utilisateur non authentifié");
        }

        return userId;
    }

    private static string MaskCardNumber(string cardNumber)
    {
        if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length < 4)
        {
            return "****";
        }
        return $"**** **** **** {cardNumber[^4..]}";
    }

    private static bool IsValidLuhn(string cardNumber)
    {
        if (string.IsNullOrEmpty(cardNumber))
            return false;

        int sum = 0;
        bool alternate = false;

        for (int i = cardNumber.Length - 1; i >= 0; i--)
        {
            if (!char.IsDigit(cardNumber[i]))
                return false;

            int digit = cardNumber[i] - '0';

            if (alternate)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
            alternate = !alternate;
        }

        return sum % 10 == 0;
    }
}