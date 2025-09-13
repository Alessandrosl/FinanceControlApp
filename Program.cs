using FinanceControlApp.Data;
using FinanceControlApp.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace FinanceControlApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Set up configuration from appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Check if today is the 30th of the month
            if (DateTime.Now.Day != 30)
            {
                Console.WriteLine("O relatório de contas a vencer é executado apenas no dia 30 de cada mês.");
                return;
            }

            try
            {
                // Initialize services
                var dbManager = new DatabaseManager(configuration);
                var emailService = new EmailService(configuration);

                // Fetch expenses due in the next month
                var upcomingExpenses = dbManager.GetExpensesForNextMonth();
                Console.WriteLine($"Encontradas {upcomingExpenses.Count} contas a vencer no próximo mês.");

                // Hardcoded recipient for this example
                string recipientEmail = "seu_email_para_receber_alertas@example.com";

                // Send the email report
                emailService.SendUpcomingBillsReport(upcomingExpenses, recipientEmail);
                Console.WriteLine("Relatório de contas enviado com sucesso!");

                // Log the email status in the database
                var log = new Models.EmailLog
                {
                    Recipient = recipientEmail,
                    Subject = "Relatório de Contas a Vencer no Próximo Mês",
                    Status = "Succeeded"
                };
                dbManager.LogEmailStatus(log);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao executar o serviço de relatório: {ex.Message}");
                // Log the failure in the database
                try
                {
                    var dbManager = new DatabaseManager(configuration);
                    var log = new Models.EmailLog
                    {
                        Recipient = "seu_email_para_receber_alertas@example.com",
                        Subject = "Relatório de Contas a Vencer no Próximo Mês",
                        Status = $"Failed: {ex.Message.Substring(0, Math.Min(ex.Message.Length, 200))}"
                    };
                    dbManager.LogEmailStatus(log);
                }
                catch (Exception logEx)
                {
                    Console.WriteLine($"Erro ao tentar logar o erro no banco de dados: {logEx.Message}");
                }
            }
        }
    }
}