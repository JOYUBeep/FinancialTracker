using FinancialTracker.Core.Application;
using FinancialTracker.Core.Application.Abstractions;
using FinancialTracker.Core.Application.Services;
using FinancialTracker.Infrastructure;

var options = new WebApplicationOptions
{
    WebRootPath = "Web/wwwroot",
    Args = args
};

var builder = WebApplication.CreateBuilder(options);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// ===== Infrastructure Layer =====
// Register in-memory store (singleton for application lifetime)
builder.Services.AddSingleton<InMemoryStore>();

// Register Unit of Work pattern
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ===== Application Layer =====
// Register repository interfaces (via UnitOfWork)
// No need to register explicitly as they're managed by UnitOfWork

// Register application services
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IFinancialReportService, FinancialReportService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();

// Keep legacy service for backward compatibility during migration
builder.Services.AddSingleton<LedgerService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
