namespace GerenciadorDePartidas.Domain.Abstractions;

public record Error(string Property, string Message, ErrorType ErrorType);