namespace GerenciadorDePartidas.Domain.Abstractions;

public enum ErrorType
{
    NotFound, 
    Validation, 
    BadRequest, 
    BadGateway, 
    ServiceUnavailable, 
    Unauthorized
}