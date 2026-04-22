using System;
using Domain;
using Npgsql;

namespace Infrastructure.service
{
    public class ClientService : IClientService
    {
        string connectionstring = "Host=localhost;Post=5432;Username=postgres;Database=Clients_cs;Password=340025202";

        public void AddClient(Client client)
        {
            using var connection = new NpgsqlConnection(connectionstring);
            connection.Open();
            var sql = @$"insert into clients (id, full_name, birth_date, email, phone, address, account_number, account_type, balance, branch) " +
                $"values (@id, @full_name, @birth_date, @email, @phone, @address, @account_number, @account_type, @balance, @branch)";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", client.Id);
            command.Parameters.AddWithValue("full_name", client.FullName);
            command.Parameters.AddWithValue("birth_date", client.BirthDate);
            command.Parameters.AddWithValue("email", client.Email);
            command.Parameters.AddWithValue("phone", client.Phone);
            command.Parameters.AddWithValue("address", client.Address);
            command.Parameters.AddWithValue("account_number", client.AccountNumber);
            command.Parameters.AddWithValue("account_type", client.AccountType);
            command.Parameters.AddWithValue("balance", client.Balance);
            command.Parameters.AddWithValue("branch", client.Branch);
            var result = command.ExecuteNonQuery();

            if (result > 0)
            {
                Console.WriteLine("Client added successfully.");
            }
            else
            {
                Console.WriteLine("Failed to add client");
            }
        }

        public void DeleteClient(int id)
        {
            using var connection = new NpgsqlConnection(connectionstring);
            connection.Open();
            var sql = "delete from clients where id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            var result = command.ExecuteNonQuery();

            if (result > 0)
            {
                Console.WriteLine("Client deleted successfully.");
            }
            else
            {
                Console.WriteLine("Failed to delete client");
            }
        }

        public List<Client> GetAllClients()
        {
            List<Client> clients = new List<Client>();
            using var connection = new NpgsqlConnection(connectionstring);
            connection.Open();
            var sql = "select * from clients";
            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var client = new Client()
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    BirthDate = reader.GetDateTime(2),
                    Email = reader.GetString(3),
                    Phone = reader.GetString(4),
                    Address = reader.GetString(5),
                    AccountNumber = reader.GetString(6),
                    AccountType = reader.GetString(7),
                    Balance = reader.GetDecimal(8),
                    Branch = reader.GetString(9)
                };
                clients.Add(client);
            }
            return clients;
        }

        public void GetClientById(int id)
        {
            using var connection = new NpgsqlConnection(connectionstring);
            connection.Open();
            var sql = "select * from clients where id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var client = new Client()
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    BirthDate = reader.GetDateTime(2),
                    Email = reader.GetString(3),
                    Phone = reader.GetString(4),
                    Address = reader.GetString(5),
                    AccountNumber = reader.GetString(6),
                    AccountType = reader.GetString(7),
                    Balance = reader.GetDecimal(8),
                    Branch = reader.GetString(9)
                };
                Console.WriteLine($"Client found: {client.FullName}");
            }
            else
            {
                Console.WriteLine("Client not found");
            }
        }



        public void UpdateClient(Client client)
        {
            using var connection = new NpgsqlConnection(connectionstring);
            connection.Open();
            var sql = @$"update clients set full_name = @full_name, birth_date = @birth_date, email = @email, phone = @phone, address = @address, account_number = @account_number, account_type = @account_type, balance = @balance, branch = @branch where id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", client.Id);
            command.Parameters.AddWithValue("full_name", client.FullName);
            command.Parameters.AddWithValue("birth_date", client.BirthDate);
            command.Parameters.AddWithValue("email", client.Email);
            command.Parameters.AddWithValue("phone", client.Phone);
            command.Parameters.AddWithValue("address", client.Address);
            command.Parameters.AddWithValue("account_number", client.AccountNumber);
            command.Parameters.AddWithValue("account_type", client.AccountType);
            command.Parameters.AddWithValue("balance", client.Balance);
            command.Parameters.AddWithValue("branch", client.Branch);
            var result = command.ExecuteNonQuery();

            if (result > 0)
            {
                Console.WriteLine("Client updated successfully.");
            }
            else
            {
                Console.WriteLine("Failed to update client");
            }
        }
    }
}
