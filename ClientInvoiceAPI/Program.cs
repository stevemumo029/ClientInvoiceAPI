using ClientInvoiceAPI.Data;
using ClientInvoiceAPI.Models;
var builder = WebApplication.CreateBuilder(args);

//Register OpenAPI and our custom SQL Server Repository
builder.Services.AddOpenApi();
builder.Services.AddScoped<InvoiceRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

//1. Get all clients
app.MapGet("/api/clients", async (InvoiceRepository repo) =>
{
    var clients = await repo.GetAllClientsAsync();
    return Results.Ok(clients);
});

//2.Get all invoices 
app.MapGet("/api/invoices", async (InvoiceRepository repo) =>
{
    var invoices = await repo.GetAllInvoicesAsync();
    return Results.Ok(invoices);
});

//3. POST create a new invoice
app.MapPost("/api/invoices", async (CreateInvoiceRequest request, InvoiceRepository repo) =>
{
    if (request.Amount <= 0)
        return Results.BadRequest(new { Error = "Invoice amount must be greater than zero." });
    
    try
    {
        var newId = await repo.CreateInvoiceAsync(request);
        return Results.Created($"/api/invoices/{newId}", new { Invoice = newId, Message = "Invoice created." });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new
        {
            Error = "Invalid ClientId or database error.",
            Details = ex.Message
        });
    }

});

//4. PUT mark an invoice as Paid
app.MapPut("/api/invoices/{id:int}/pay", async (int id, InvoiceRepository repo) =>
{
    var updated = await repo.MarkInvoicePaidAsync(id);
    return updated
    ? Results.Ok(new { Message = $"Invoice #{id} marked as Paid" })
    : Results.NotFound(new { Error = $"Invoice #{id} not found" });

});

app.Run();