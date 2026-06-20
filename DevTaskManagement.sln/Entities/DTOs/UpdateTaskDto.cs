using System.ComponentModel.DataAnnotations;

namespace Entities.DTOs;

public class UpdateTaskDto
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(120, ErrorMessage = "Başlık en fazla 120 karakter olabilir.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
}
