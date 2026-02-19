namespace FinancialTracker.Core.Domain;

public record Currency(string Code, decimal RateToBase = 1m);
