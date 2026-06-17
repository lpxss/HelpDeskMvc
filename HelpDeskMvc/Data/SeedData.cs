using HelpDeskMvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskMvc.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.MigrateAsync();

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        if (!await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
        }

        const string adminEmail = "admin@helpdesk.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Administrador",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        if (!await context.Tickets.AnyAsync())
        {
            context.Tickets.AddRange(
                new Ticket
                {
                    Title = "Computador não liga",
                    Description = "O computador da sala 3 não inicia após atualização do Windows.",
                    Status = TicketStatus.Aberto,
                    Priority = TicketPriority.Alta,
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    CreatedById = adminUser.Id
                },
                new Ticket
                {
                    Title = "Solicitar acesso ao sistema ERP",
                    Description = "Novo colaborador precisa de acesso ao módulo financeiro.",
                    Status = TicketStatus.EmAndamento,
                    Priority = TicketPriority.Media,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    CreatedById = adminUser.Id
                },
                new Ticket
                {
                    Title = "Impressora com papel atolado",
                    Description = "Impressora do RH está travando com frequência.",
                    Status = TicketStatus.Resolvido,
                    Priority = TicketPriority.Baixa,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-3),
                    CreatedById = adminUser.Id
                });

            await context.SaveChangesAsync();
        }
    }
}
