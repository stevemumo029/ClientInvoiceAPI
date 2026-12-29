namespace ClientInvoiceAPI.Models;

public record Client(int ClientId, string CompanyName, string ContactEmail, DateTime CreatedAt);
public record CreateClientRequest(string CompanyName, string ContactEmail);

public record Invoice(int InvoiceId, int ClientId, decimal Amount, string Status, DateTime DueDate);
public record CreateInvoiceRequest(int ClientId, decimal Amount, DateTime DueDate);
