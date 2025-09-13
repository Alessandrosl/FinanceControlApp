using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceControlApp
{
    public class Connection
    {
        "ConnectionStrings": 
        {
            "DefaultConnection": "Server=localhost;Database=financial_control;Uid=root;Pwd=sua_senha_aqui;"
        }
        "EmailService":
        {
            "Host": "smtp.gmail.com",
            "Port": 587,
            "EnableSsl": true,
            "SenderEmail": "seu_email_aqui@gmail.com",
            "SenderName": "Seu Controle Financeiro",
            "AppPassword": "sua_senha_de_app_aqui"
         }
    }
}
