using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDeskMvc.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
    [Display(Name = "Título")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [Display(Name = "Descrição")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Status")]
    public TicketStatus Status { get; set; } = TicketStatus.Aberto;

    [Display(Name = "Prioridade")]
    public TicketPriority Priority { get; set; } = TicketPriority.Media;

    [Display(Name = "Criado em")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Atualizado em")]
    public DateTime? UpdatedAt { get; set; }

    [Display(Name = "Criado por")]
    public string? CreatedById { get; set; }

    [ForeignKey(nameof(CreatedById))]
    public ApplicationUser? CreatedBy { get; set; }
}
