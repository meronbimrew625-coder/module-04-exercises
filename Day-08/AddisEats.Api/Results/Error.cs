namespace AddisEats.Api.Results;

public sealed record Error(string Code, string Message, int Status);
