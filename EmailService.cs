//using FinanceControlApp.Models;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace FinanceControlApp.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly string _senderEmail;
        private readonly string _senderName;
        private readonly string _appPassword;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration.GetSection("EmailService");
            _senderEmail = _configuration["SenderEmail"];
            _senderName = _configuration["SenderName"];
            _appPassword = _configuration["AppPassword"];
        }

        public void SendUpcomingBillsReport(List<Expense> expenses, string recipientEmail)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_senderName, _senderEmail));
            message.To.Add(new MailboxAddress("", recipientEmail));
            message.Subject = "Relatório de Contas a Vencer no Próximo Mês";

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = GenerateHtmlReport(expenses);

            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                client.Connect(_configuration["Host"], int.Parse(_configuration["Port"]), bool.Parse(_configuration["EnableSsl"]));
                client.Authenticate(_senderEmail, _appPassword);
                client.Send(message);
                client.Disconnect(true);
            }
        }

        private string GenerateHtmlReport(List<Expense> expenses)
        {
            var html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang='pt-BR'>");
            html.AppendLine("<head>");
            html.AppendLine("<title>Relatório de Contas a Vencer</title>");
            html.AppendLine("<style>");
            html.AppendLine("body { font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px; }");
            html.AppendLine(".container { background-color: #fff; border-radius: 8px; box-shadow: 0 0 10px rgba(0,0,0,0.1); padding: 20px; }");
            html.AppendLine("h1 { color: #333; }");
            html.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
            html.AppendLine("th, td { padding: 12px; text-align: left; border-bottom: 1px solid #ddd; }");
            html.AppendLine("th { background-color: #f2f2f2; }");
            html.AppendLine("tfoot td { font-weight: bold; }");
            html.AppendLine(".positive { color: green; }");
            html.AppendLine(".negative { color: red; }");
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("<div class='container'>");
            html.AppendLine("<h1>Contas a Vencer no Próximo Mês</h1>");

            if (expenses.Count == 0)
            {
                html.AppendLine("<p>Parabéns! Nenhuma conta a vencer no próximo mês.</p>");
            }
            else
            {
                html.AppendLine("<table>");
                html.AppendLine("<thead><tr><th>Descrição</th><th>Valor</th><th>Vencimento</th></tr></thead>");
                html.AppendLine("<tbody>");
                decimal totalAmount = 0;
                foreach (var expense in expenses)
                {
                    html.AppendLine($"<tr><td>{expense.Description}</td><td>R$ {expense.Amount:N2}</td><td>{expense.DueDate:dd/MM/yyyy}</td></tr>");
                    totalAmount += expense.Amount;
                }
                html.AppendLine("</tbody>");
                html.AppendLine("<tfoot><tr><td colspan='2'>**Total de Despesas**</td><td>**R$ {totalAmount:N2}**</td></tr></tfoot>");
                html.AppendLine("</table>");
            }

            html.AppendLine("</div>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            return html.ToString();
        }
    }
}