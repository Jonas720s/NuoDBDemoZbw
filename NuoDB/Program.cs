using System;
using NuoDb.Data.Client;

namespace NuoDBDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Leider kann keine EF Core Demo gemacht werden, da das Nuget Packet NuoDb.EntityFrameworkCore.NuoDb
            // eine Lizenz benötigt
            string connString = "Server=localhost:48004;Database=test;User=dba;Password=passwordDemoDB;Schema=USER";

            try
            {
                using (var connection = new NuoDbConnection(connString))
                {
                    connection.Open();
                    Console.WriteLine("Connection to NuoDB successfully established!");

                    var createCmd = connection.CreateCommand();
                    createCmd.CommandText = "CREATE TABLE IF NOT EXISTS Students (Id INT PRIMARY KEY, Name TEXT)";
                    createCmd.ExecuteNonQuery();

                    var insertCmd = connection.CreateCommand();
                    insertCmd.CommandText = "INSERT INTO Students (Id, Name) VALUES (1, 'Max Mustermann') ON DUPLICATE KEY UPDATE Name = 'Max Mustermann'";
                    insertCmd.ExecuteNonQuery();
                    Console.WriteLine("Test data inserted.");

                    var selectCmd = connection.CreateCommand();
                    selectCmd.CommandText = "SELECT * FROM Students";
                    using (var reader = selectCmd.ExecuteReader())
                    {
                        Console.WriteLine("Results from database:");
                        while (reader.Read())
                        {
                            Console.WriteLine($"- ID: {reader["Id"]}, Name: {reader["Name"]}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}