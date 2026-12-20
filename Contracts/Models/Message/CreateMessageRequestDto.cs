using System.ComponentModel.DataAnnotations;

namespace Contracts.Models.Message;

public class CreateMessageRequestDto
{
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Text { get; set; } = string.Empty;
}
