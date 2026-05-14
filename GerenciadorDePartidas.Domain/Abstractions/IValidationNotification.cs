namespace GerenciadorDePartidas.Domain.Abstractions;

public interface IValidationNotification
{
    ErrorType ErrorType { get; }
    IReadOnlyDictionary<string, string[]> Notifications { get; }
    bool HasNotification { get; }
    void Raise(Dictionary<string, string[]> validationResult);
    void Raise(Error error);
    void Clear();
}