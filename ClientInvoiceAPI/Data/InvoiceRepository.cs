using Microsoft.Data.SqlClient;
using ClientInvoiceAPI.Models;

namespace ClientInvoiceAPI.Data;

public class InvoiceRepository(IConfiguration config)
{
    private readonly string _connString = config.GetConnectionString("DefaultConnection")!;

    public async Task<List<Client>> GetAllClientsAsync()
    {
        var clients = new List<Client>();
        using var conn = new SqlConnection(_connString);
        await conn.OpenAsync();

        var cmd = new SqlCommand("SELECT ClientId, CompanyName, ContactEmail, CreatedAt FROM Clients", conn);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            clients.Add(new Client(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetDateTime(3)
            ));
        }
        return clients;
    }

    public async Task<int> CreateClientAsync(CreateClientRequest req)
    {
        using var conn = new SqlConnection(_connString);
        await conn.OpenAsync();

        var sql = @"INSERT INTO Clients (CompanyName, ContactEmail) 
                    OUTPUT INSERTED.ClientId 
                    VALUES (@CompanyName, @ContactEmail)";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CompanyName", req.CompanyName);
        cmd.Parameters.AddWithValue("@ContactEmail", req.ContactEmail);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<List<Invoice>> GetAllInvoicesAsync()
    {
        var invoices = new List<Invoice>();
        using var conn = new SqlConnection(_connString);
        await conn.OpenAsync();

        var cmd = new SqlCommand("SELECT InvoiceId, ClientId, Amount, Status, DueDate FROM Invoices", conn);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            invoices.Add(new Invoice(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetDecimal(2),
                reader.GetString(3),
                reader.GetDateTime(4)
            ));
        }
        return invoices;
    }

    public async Task<int> CreateInvoiceAsync(CreateInvoiceRequest req)
    {
        using var conn = new SqlConnection(_connString);
        await conn.OpenAsync();

        var sql = @"INSERT INTO Invoices (ClientId, Amount, Status, DueDate) 
                    OUTPUT INSERTED.InvoiceId 
                    VALUES (@ClientId, @Amount, 'Pending', @DueDate)";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ClientId", req.ClientId);
        cmd.Parameters.AddWithValue("@Amount", req.Amount);
        cmd.Parameters.AddWithValue("@DueDate", req.DueDate);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<bool> MarkInvoicePaidAsync(int invoiceId)
    {
        using var conn = new SqlConnection(_connString);
        await conn.OpenAsync();

        var sql = "UPDATE Invoices SET Status = 'Paid' WHERE InvoiceId = @InvoiceId";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);

        int rowsAffected = await cmd.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }
}
