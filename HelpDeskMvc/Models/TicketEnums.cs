namespace HelpDeskMvc.Models;

public enum TicketStatus
{
    Aberto = 0,
    EmAndamento = 1,
    Resolvido = 2,
    Fechado = 3
}

public enum TicketPriority
{
    Baixa = 0,
    Media = 1,
    Alta = 2,
    Critica = 3
}
