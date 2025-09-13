using FinanceControlApp.Models;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace FinanceControlApp.Data
{
    public class DatabaseManager
    {
        private readonly string _connectionString;

        public DatabaseManager(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public void LogEmailStatus(EmailLog log)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO email_logs (recipient, subject, status) VALUES (@recipient, @subject, @status)";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@recipient", log.Recipient);
                    cmd.Parameters.AddWithValue("@subject", log.Subject);
                    cmd.Parameters.AddWithValue("@status", log.Status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Expense> GetExpensesForNextMonth()
        {
            var expenses = new List<Expense>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var nextMonth = DateTime.Today.AddMonths(1);
                var startDate = new DateTime(nextMonth.Year, nextMonth.Month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                string query = "SELECT id, description, amount, due_date, is_paid FROM expenses WHERE due_date >= @startDate AND due_date <= @endDate AND is_paid = FALSE";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@startDate", startDate);
                    cmd.Parameters.AddWithValue("@endDate", endDate);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            expenses.Add(new Expense
                            {
                                Id = reader.GetInt32("id"),
                                Description = reader.GetString("description"),
                                Amount = reader.GetDecimal("amount"),
                                DueDate = reader.GetDateTime("due_date"),
                                IsPaid = reader.GetBoolean("is_paid")
                            });
                        }
                    }
                }
            }
            return expenses;
        }
    }
}